

namespace FridaGui.Extensions.Commands
{
    public static class FridaServerDownloader
    {
        static FridaServerDownloader()
        {
        }

        private static readonly Dictionary<string, string[]> AbiMap = new(StringComparer.OrdinalIgnoreCase)
        {
            // device ABI -> frida asset keyword candidates
            { "arm64-v8a", new[] { "android-arm64", "android-armv8", "android-aarch64" } },
            { "aarch64", new[] { "android-arm64", "android-armv8", "android-aarch64" } },
            { "armeabi-v7a", new[] { "android-arm", "android-armv7" } },
            { "armeabi", new[] { "android-arm", "android-armv7" } },
            { "x86_64", new[] { "android-x86_64", "android-x86-64" } },
            { "x86", new[] { "android-x86" } },
            // generic fallbacks
            { "default", new[] { "android-arm64", "android-arm", "android-x86_64", "android-x86" } }
        };

        public static async Task<string> DownloadLatestFridaGadget(string serial = null, string abiOverride = null, IProgress<double> progress = null, CancellationToken cancellationToken = default)
        {
            string abi = abiOverride;
            if (string.IsNullOrWhiteSpace(abi))
            {
                if (string.IsNullOrWhiteSpace(serial))
                    throw new ArgumentException("Either serial or abiOverride must be provided.");

                abi = await RunAdbGetpropAsync(serial, "ro.product.cpu.abi", cancellationToken).ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(abi))
                {
                    var abilist = await RunAdbGetpropAsync(serial, "ro.product.cpu.abilist", cancellationToken).ConfigureAwait(false);
                    if (!string.IsNullOrWhiteSpace(abilist))
                        abi = abilist.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim();
                }

                if (string.IsNullOrWhiteSpace(abi))
                    throw new InvalidOperationException("Unable to determine device ABI via adb. Provide abiOverride.");
            }

            abi = abi.Trim().ToLowerInvariant();

            var candidates = new List<string>();
            if (AbiMap.TryGetValue(abi, out var arr))
                candidates.AddRange(arr);

            string simpleToken = abi
                .Replace("armeabi-v7a", "armv7")
                .Replace("armeabi", "armv7")
                .Replace("arm64-v8a", "arm64")
                .Replace("aarch64", "arm64")
                .Replace("x86_64", "x86_64")
                .Replace("x86", "x86");

            if (!string.IsNullOrWhiteSpace(simpleToken))
                candidates.Add(simpleToken);

            if (AbiMap.TryGetValue("default", out var def))
                candidates.AddRange(def);

            candidates = candidates
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var release = await GithubRelease.GetLatestRelease().ConfigureAwait(false);
            if (release?.Assets == null || release.Assets.Count == 0)
                throw new InvalidOperationException("No assets found in latest Frida release.");

            GithubRelease.FridaAsset chosen = null;

            foreach (var cand in candidates)
            {
                var lcand = cand.ToLowerInvariant();
                chosen = release.Assets.FirstOrDefault(a =>
                {
                    var lname = (a?.Name ?? string.Empty).ToLowerInvariant();
                    return lname.Contains("frida-gadget")
                           && lname.Contains("android")
                           && (lname.Contains(lcand) || lname.Contains("-" + lcand) || lname.Contains("_" + lcand));
                });
                if (chosen != null) break;
            }

            if (chosen == null)
            {
                chosen = release.Assets.FirstOrDefault(a =>
                {
                    var lname = (a?.Name ?? string.Empty).ToLowerInvariant();
                    return lname.Contains("frida-gadget") && lname.Contains("android");
                });
            }

            if (chosen == null || string.IsNullOrWhiteSpace(chosen.BrowserDownloadUrl))
                throw new InvalidOperationException("Suitable frida-gadget asset not found in latest release. Consider specifying ABI manually.");

            var http = HttpClientFactory.CreateClient();
            using (var downloadResp = await http.GetAsync(chosen.BrowserDownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
            {
                downloadResp.EnsureSuccessStatusCode();

                var total = downloadResp.Content.Headers.ContentLength ?? -1L;
                await using var contentStream = await downloadResp.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);

                if (!Directory.Exists("tmp"))
                    Directory.CreateDirectory("tmp");

                var fileName = string.IsNullOrWhiteSpace(chosen.Name)
                    ? Path.GetFileName(new Uri(chosen.BrowserDownloadUrl).AbsolutePath)
                    : chosen.Name;

                var outPath = Path.Combine("tmp", fileName);

                await using var fileStream = File.Create(outPath);

                var buffer = new byte[81920];
                long totalRead = 0;
                int read;
                while ((read = await contentStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(false)) > 0)
                {
                    await fileStream.WriteAsync(buffer, 0, read, cancellationToken).ConfigureAwait(false);
                    totalRead += read;

                    if (total > 0 && progress != null)
                        progress.Report((double)totalRead / total);
                }

                progress?.Report(1.0);
                return outPath;
            }
        }

        public static async Task<string> DownloadLatestFridaServer(string serial = null, string abiOverride = null, IProgress<double> progress = null, CancellationToken cancellationToken = default)
        {
            string abi = abiOverride;
            if (string.IsNullOrWhiteSpace(abi))
            {
                if (string.IsNullOrWhiteSpace(serial))
                    throw new ArgumentException("Either serial or abiOverride must be provided.");

                abi = await RunAdbGetpropAsync(serial, "ro.product.cpu.abi", cancellationToken).ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(abi))
                {
                    var abilist = await RunAdbGetpropAsync(serial, "ro.product.cpu.abilist", cancellationToken).ConfigureAwait(false);
                    if (!string.IsNullOrWhiteSpace(abilist))
                        abi = abilist.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim();
                }

                if (string.IsNullOrWhiteSpace(abi))
                    throw new InvalidOperationException("Unable to determine device ABI via adb. Provide abiOverride.");
            }

            abi = abi.Trim().ToLowerInvariant();

            var candidates = new List<string>();

            if (AbiMap.TryGetValue(abi, out var arr))
                candidates.AddRange(arr);

            candidates.AddRange(AbiMap["default"]);
            candidates = candidates.Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            var release = await GithubRelease.GetLatestRelease().ConfigureAwait(false);
            if (release?.Assets == null || release.Assets.Count == 0)
                throw new InvalidOperationException("No assets found in latest Frida release.");

            GithubRelease.FridaAsset chosen = null;

            foreach (var cand in candidates)
            {
                chosen = release.Assets.FirstOrDefault(a =>
                {
                    var lname = (a?.Name ?? string.Empty).ToLowerInvariant();
                    return lname.Contains("frida-server")
                           && lname.Contains("android")
                           && lname.Contains((cand ?? string.Empty).ToLowerInvariant());
                });
                if (chosen != null) break;
            }

            if (chosen == null)
            {
                chosen = release.Assets.FirstOrDefault(a =>
                {
                    var lname = (a?.Name ?? string.Empty).ToLowerInvariant();
                    return lname.Contains("frida-server") && lname.Contains("android");
                });
            }

            if (chosen == null || string.IsNullOrWhiteSpace(chosen.BrowserDownloadUrl))
                throw new InvalidOperationException("Suitable frida-server asset not found in latest release. Consider specifying ABI manually.");

            var http = HttpClientFactory.CreateClient(); // pastikan sudah set UA & Accept header di factory
            using (var downloadResp = await http.GetAsync(chosen.BrowserDownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
            {
                downloadResp.EnsureSuccessStatusCode();

                var total = downloadResp.Content.Headers.ContentLength ?? -1L;
                await using var contentStream = await downloadResp.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);

                if (!Directory.Exists("tmp"))
                    Directory.CreateDirectory("tmp");

                var fileName = string.IsNullOrWhiteSpace(chosen.Name)
                    ? Path.GetFileName(new Uri(chosen.BrowserDownloadUrl).AbsolutePath)
                    : chosen.Name;

                var outPath = Path.Combine("tmp", fileName);

                await using var fileStream = File.Create(outPath);

                var buffer = new byte[81920];
                long totalRead = 0;
                int read;
                while ((read = await contentStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(false)) > 0)
                {
                    await fileStream.WriteAsync(buffer, 0, read, cancellationToken).ConfigureAwait(false);
                    totalRead += read;

                    if (total > 0 && progress != null)
                    {
                        progress.Report((double)totalRead / total);
                    }
                }
                progress?.Report(1.0);

                return outPath;
            }
        }

        private static async Task<string> RunAdbGetpropAsync(string serial, string prop, CancellationToken cancellationToken)
        {
            var psi = new ProcessStartInfo
            {
                FileName = Constants.ADB_FILE,
                Arguments = $"-s {EscapeArg(serial)} shell getprop {EscapeArg(prop)}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var proc = Process.Start(psi);
            if (proc == null) throw new InvalidOperationException("Failed to start adb process.");
            string outp = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync(cancellationToken);
            return outp?.Trim().Trim('[', ']') ?? "";
        }

        private static string EscapeArg(string s)
        {
            if (string.IsNullOrEmpty(s)) return "\"\"";
            if (s.Contains(' ') || s.Contains('"')) return "\"" + s.Replace("\"", "\\\"") + "\"";
            return s;
        }
    }

}
