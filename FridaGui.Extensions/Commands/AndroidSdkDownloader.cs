using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace FridaGui.Extensions.Commands
{
    public sealed class AndroidSdkDownloader
    {
        private const string RepoIndexUrl = "https://dl.google.com/android/repository/repository2-1.xml";
        private const string PlatformToolsLatestUrlTemplate = "https://dl.google.com/android/repository/platform-tools-latest-{0}.zip"; // {windows|linux|darwin}
        private const string RepoBaseUrl = "https://dl.google.com/android/repository/";

        // ===================== PUBLIC (STATIC) =====================

        // Mengunduh platform-tools ZIP terbaru; return path ZIP
        public static async System.Threading.Tasks.Task<string> DownloadPlatformTools(string destDirectory, System.Threading.CancellationToken ct = default)
        {
            System.ArgumentNullException.ThrowIfNull(destDirectory);

            var http = HttpClientFactory.CreateClient();
            var osTag = GetOsTagPlatformTools(); // windows | linux | darwin
            var url = string.Format(PlatformToolsLatestUrlTemplate, osTag);

            System.IO.Directory.CreateDirectory(destDirectory);
            var zipPath = System.IO.Path.Combine(destDirectory, $"platform-tools-latest-{osTag}.zip");

            await DownloadFileAsync(http, url, zipPath, ct);
            return zipPath;
        }

        // Mengunduh build-tools ZIP (versi spesifik atau latest); return path ZIP (string)
        public static async System.Threading.Tasks.Task<string> DownloadBuildTools(string destDirectory, string? version = null, System.Threading.CancellationToken ct = default)
        {
            System.ArgumentNullException.ThrowIfNull(destDirectory);

            var http = HttpClientFactory.CreateClient();
            var repoXml = await http.GetStringAsync(RepoIndexUrl, ct);
            var osTag = GetOsTagRepo(); // windows | linux | macosx

            var all = EnumerateBuildTools(repoXml, osTag).ToList();
            if (all.Count == 0)
                throw new System.InvalidOperationException("Build-Tools package tidak ditemukan untuk OS saat ini.");

            (string version, string url) chosen;
            if (!string.IsNullOrWhiteSpace(version) && !version.Equals("latest", System.StringComparison.OrdinalIgnoreCase))
            {
                var exact = all.FirstOrDefault(x => System.StringComparer.OrdinalIgnoreCase.Equals(x.version, version));
                if (exact.version != null)
                {
                    chosen = exact;
                }
                else
                {
                    var req = NormalizeVersionForCompare(version);
                    var sameMajor = all.Where(x => NormalizeVersionForCompare(x.version).Major == req.Major);
                    chosen = sameMajor.Any()
                        ? MaxBy(sameMajor, v => NormalizeVersionForCompare(v.version))
                        : MaxBy(all, v => NormalizeVersionForCompare(v.version));
                }
            }
            else
            {
                chosen = MaxBy(all, v => NormalizeVersionForCompare(v.version));
            }

            if (string.IsNullOrWhiteSpace(chosen.url))
                throw new System.InvalidOperationException("Build-Tools package tidak ditemukan untuk versi yang diminta.");

            System.IO.Directory.CreateDirectory(destDirectory);
            var fileName = GetFileNameFromUrl(chosen.url) ?? $"build-tools_{chosen.version}_{osTag}.zip";
            var zipPath = System.IO.Path.Combine(destDirectory, fileName);

            await DownloadFileAsync(http, chosen.url, zipPath, ct);
            return zipPath;
        }

        // ===================== INTERNALS =====================

        private static string GetOsTagPlatformTools()
        {
            if (System.OperatingSystem.IsWindows()) return "windows";
            if (System.OperatingSystem.IsLinux()) return "linux";
            if (System.OperatingSystem.IsMacOS()) return "darwin";   // platform-tools pakai "darwin"
            return "linux";
        }

        private static string GetOsTagRepo()
        {
            if (System.OperatingSystem.IsWindows()) return "windows";
            if (System.OperatingSystem.IsLinux()) return "linux";
            if (System.OperatingSystem.IsMacOS()) return "macosx";   // build-tools dalam repo XML pakai "macosx"
            return "linux";
        }

        private static async System.Threading.Tasks.Task DownloadFileAsync(System.Net.Http.HttpClient http, string url, string destPath, System.Threading.CancellationToken ct)
        {
            using var resp = await http.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead, ct);
            resp.EnsureSuccessStatusCode();
            await using var fs = new System.IO.FileStream(destPath, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None);
            await resp.Content.CopyToAsync(fs, ct);
        }

        private static string? GetFileNameFromUrl(string url)
        {
            var uri = new System.Uri(url, System.UriKind.Absolute);
            return System.IO.Path.GetFileName(uri.LocalPath);
        }

        // Parse repository2-1.xml tanpa namespace (LocalName)
        private static System.Collections.Generic.IEnumerable<(string version, string url)> EnumerateBuildTools(string repoXml, string osTag)
        {
            var doc = System.Xml.Linq.XDocument.Parse(repoXml);

            var remotePackages = doc.Descendants()
                .Where(e => e.Name.LocalName == "remotePackage")
                .Where(e => ((string?)e.Attribute("path"))?.StartsWith("build-tools;", System.StringComparison.OrdinalIgnoreCase) == true);

            foreach (var pkg in remotePackages)
            {
                var pathAttr = (string?)pkg.Attribute("path") ?? "";
                var ver = pathAttr.Split(';').LastOrDefault();
                if (string.IsNullOrWhiteSpace(ver)) continue;

                var archives = pkg.Descendants().FirstOrDefault(e => e.Name.LocalName == "archives");
                if (archives is null) continue;

                // host-os cocok; jika tidak ada, fallback ke archive pertama yang punya <url>
                var archive = archives.Elements().Where(e => e.Name.LocalName == "archive")
                    .FirstOrDefault(a =>
                    {
                        var hostOs = a.Elements().FirstOrDefault(x => x.Name.LocalName == "host-os")?.Value?.Trim();
                        return !string.IsNullOrEmpty(hostOs) && hostOs.Equals(osTag, System.StringComparison.OrdinalIgnoreCase);
                    })
                    ?? archives.Elements().FirstOrDefault(e => e.Name.LocalName == "archive");

                if (archive is null) continue;

                var complete = archive.Elements().FirstOrDefault(e => e.Name.LocalName == "complete");
                var urlRel = complete?.Elements().FirstOrDefault(e => e.Name.LocalName == "url")?.Value
                             ?? archive.Elements().FirstOrDefault(e => e.Name.LocalName == "url")?.Value;

                if (string.IsNullOrWhiteSpace(urlRel)) continue;

                var absUrl = ToAbsoluteRepoUrl(urlRel);
                yield return (ver!, absUrl);
            }
        }

        private static string ToAbsoluteRepoUrl(string relativeOrAbsolute)
        {
            if (System.Uri.TryCreate(relativeOrAbsolute, System.UriKind.Absolute, out var abs))
                return abs.ToString();
            return new System.Uri(new System.Uri(RepoBaseUrl), relativeOrAbsolute).ToString();
        }

        private static System.Version NormalizeVersionForCompare(string v)
        {
            var core = v.Split('-', '+')[0];
            var parts = core.Split('.');
            if (parts.Length == 1) core += ".0";
            if (parts.Length == 2) core += ".0";
            return System.Version.Parse(core);
        }

        private static TSource MaxBy<TSource, TKey>(System.Collections.Generic.IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector)
            where TKey : System.IComparable<TKey>
        {
            using var e = source.GetEnumerator();
            if (!e.MoveNext()) throw new System.InvalidOperationException("Sequence contains no elements");
            var max = e.Current;
            var maxKey = keySelector(max);
            while (e.MoveNext())
            {
                var cur = e.Current;
                var key = keySelector(cur);
                if (key.CompareTo(maxKey) > 0)
                {
                    max = cur;
                    maxKey = key;
                }
            }
            return max;
        }
    }

}
