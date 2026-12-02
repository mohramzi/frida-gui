using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FridaGui.Extensions.Commands
{
    public class FileEntry
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public bool IsDirectory { get; set; }
        public long? Size { get; set; }
        public string Permissions { get; set; } // e.g. -rw-r--r--
        public string Owner { get; set; }
        public string Group { get; set; }
        public DateTime? ModifiedTime { get; set; }
        public string RawListing { get; set; } // original ls -l line for debugging
        public bool IsSymlink { get; set; }
        public string SymlinkTarget { get; set; }
    }

    public static class AdbFileManager
    {
        // Simple shell single-quote escape
        private static string ShellEscape(string s)
        {
            if (s == null) return "''";
            if (!s.Contains("'")) return $"'{s}'";
            return $"'{s.Replace("'", "'\\''")}'";
        }

        private static string EscapeArgForProcess(string arg)
        {
            arg = CommandHelper.EscapeArgIfNeeded(arg);
            if (string.IsNullOrEmpty(arg)) return "\"\"";
            if (arg.Contains(' ') || arg.Contains('"')) return $"\"{arg.Replace("\"", "\\\"")}\"";
            return arg;
        }

        /// <summary>
        /// Gabungkan parent dan name menjadi full path yang rapi.
        /// Jika name sudah absolute (starts with '/'), kembalikan name.
        /// Jika parent null/empty, kembalikan name (prefixed '/').
        /// </summary>
        public static string GetFileFullPath(string parentPath, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));
            if (name.StartsWith("/")) return NormalizeSlashes(name);
            if (string.IsNullOrWhiteSpace(parentPath)) return NormalizeSlashes("/" + name);
            return NormalizeSlashes(parentPath.TrimEnd('/') + "/" + name);
        }

        private static string NormalizeSlashes(string p)
        {
            if (string.IsNullOrEmpty(p)) return p;
            return Regex.Replace(p, "/{2,}", "/");
        }

        /// <summary>
        /// Parsing line dari `ls -l` ke FileEntry. Jika parsing gagal, isi RawListing.
        /// </summary>
        private static FileEntry ParseLsLongLine(string parentPath, string line)
        {
            var entry = new FileEntry { RawListing = line };
            if (string.IsNullOrWhiteSpace(line)) return entry;

            var trimmed = line.Trim();
            // skip "total" lines upstream, but just in case:
            if (trimmed.StartsWith("total")) return entry;

            // split by whitespace but keep remainder as name
            var parts = Regex.Split(trimmed, @"\s+").ToList();
            if (parts.Count < 6)
            {
                entry.Name = trimmed;
                entry.FullPath = GetFileFullPath(parentPath, entry.Name);
                return entry;
            }

            // permissions is always first token (may be like "l?????????" etc.)
            entry.Permissions = parts[0];
            entry.IsDirectory = !string.IsNullOrEmpty(entry.Permissions) && entry.Permissions[0] == 'd';
            entry.IsSymlink = !string.IsNullOrEmpty(entry.Permissions) && entry.Permissions[0] == 'l';

            // owner/group may be '?' in busybox/android output
            string owner = parts.Count > 2 ? parts[2] : null;
            string group = parts.Count > 3 ? parts[3] : null;
            entry.Owner = owner == "?" ? null : owner;
            entry.Group = group == "?" ? null : group;

            // try common position for size (index 4)
            long parsedSize;
            if (parts.Count > 4 && long.TryParse(parts[4], out parsedSize))
                entry.Size = parsedSize;
            else
            {
                // fallback: find first numeric token (size)
                for (int i = 0; i < parts.Count; i++)
                {
                    if (long.TryParse(parts[i], out parsedSize))
                    {
                        entry.Size = parsedSize;
                        break;
                    }
                }
            }

            // Determine where the name starts by detecting a date token.
            // Android ls may produce "YYYY-MM-DD HH:MM" or "Mon dd HH:MM" or "Mon dd YYYY"
            int nameStartIndex = -1;
            for (int i = 5; i < parts.Count; i++)
            {
                // if token looks like date yyyy-mm-dd
                if (Regex.IsMatch(parts[i], @"^\d{4}-\d{2}-\d{2}$") && i + 1 < parts.Count)
                {
                    // date at i and time at i+1
                    nameStartIndex = i + 2;
                    var dateStr = $"{parts[i]} {parts[i + 1]}";
                    if (DateTime.TryParseExact(dateStr, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var dt1))
                        entry.ModifiedTime = dt1;
                    break;
                }

                // month name format e.g. "Nov" or "Jan"
                if (Regex.IsMatch(parts[i], @"^[A-Za-z]{3}$") && i + 2 < parts.Count)
                {
                    // tokens i (month), i+1 (day), i+2 (time or year)
                    nameStartIndex = i + 3;
                    var month = parts[i];
                    var day = parts[i + 1];
                    var timeOrYear = parts[i + 2];

                    DateTime parsed;
                    if (timeOrYear.Contains(":"))
                    {
                        var year = DateTime.UtcNow.Year;
                        var dateStr = $"{month} {day} {year} {timeOrYear}";
                        if (DateTime.TryParseExact(dateStr, "MMM d yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out parsed))
                            entry.ModifiedTime = parsed;
                    }
                    else
                    {
                        var dateStr = $"{month} {day} {timeOrYear}";
                        if (DateTime.TryParseExact(dateStr, "MMM d yyyy", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out parsed))
                            entry.ModifiedTime = parsed;
                    }
                    break;
                }
            }

            // If we couldn't find date pattern, fallback: assume name starts at last token
            if (nameStartIndex == -1)
            {
                nameStartIndex = Math.Max(parts.Count - 1, 0);
            }

            // Construct name from remaining tokens
            if (nameStartIndex < parts.Count)
            {
                var nameParts = parts.Skip(nameStartIndex).ToArray();
                var nameJoined = string.Join(" ", nameParts);

                // handle symlink "name -> target"
                var arrowIndex = nameJoined.IndexOf(" -> ");
                if (arrowIndex >= 0)
                {
                    entry.IsSymlink = true;
                    var left = nameJoined.Substring(0, arrowIndex).Trim();
                    var right = nameJoined.Substring(arrowIndex + 4).Trim();
                    entry.Name = left;
                    entry.SymlinkTarget = right == "?" ? null : right;
                }
                else
                {
                    entry.Name = nameJoined;
                }
            }
            else
            {
                entry.Name = parts.Last();
            }

            entry.FullPath = GetFileFullPath(parentPath, entry.Name);
            return entry;
        }
        /// <summary>
        /// List semua sub-direktori (non-recursive) tetapi mengembalikan DTO lengkap.
        /// </summary>
        public static async Task<List<FileEntry>> ListDirectories(string path, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException(nameof(path));

            var outText = await AdbServices.RunAdb(deviceSerial, $"shell su -c ls -la {ShellEscape(path)}");

            var lines = outText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).ToList();

            var result = new List<FileEntry>();
            foreach (var l in lines)
            {
                if (l.StartsWith("total")) continue;

                var e = ParseLsLongLine(path, l);
                if (e.IsDirectory)
                    result.Add(e);
            }

            return result;
        }

        /// <summary>
        /// List semua file (non-recursive) dalam folder path, mengembalikan DTO lengkap.
        /// </summary>
        public static async Task<List<FileEntry>> ListFiles(string path, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException(nameof(path));
            var outText = await AdbServices.RunAdb(deviceSerial, $"shell su -c ls -la {ShellEscape(path)}");

            var lines = outText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).ToList();

            var result = new List<FileEntry>();
            foreach (var l in lines)
            {
                if (l.StartsWith("total")) continue;

                var e = ParseLsLongLine(path, l);
                if (!e.IsDirectory)
                    result.Add(e);
            }

            return result;
        }

        /// <summary>
        /// Rename (move) file atau folder (async).
        /// </summary>
        public static async Task<string> Rename(string srcPath, string destPath, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(srcPath)) throw new ArgumentException(nameof(srcPath));
            if (string.IsNullOrWhiteSpace(destPath)) throw new ArgumentException(nameof(destPath));

            return await AdbServices.RunAdb(deviceSerial, $"shell su -c mv {ShellEscape(srcPath)} {ShellEscape(destPath)}");
        }

        /// <summary>
        /// Hapus single file (async).
        /// </summary>
        public static async Task<string> DeleteFile(string filePath, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException(nameof(filePath));

            return await AdbServices.RunAdb(deviceSerial, $"shell su -c rm {ShellEscape(filePath)}");
        }

        /// <summary>
        /// Hapus banyak file (non-recursive) - beri banyak path (async).
        /// </summary>
        public static async Task<string> DeleteFiles(IEnumerable<string> filePaths, string deviceSerial = null)
        {
            if (filePaths == null) throw new ArgumentNullException(nameof(filePaths));
            var list = filePaths.Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
            if (list.Count == 0) return string.Empty;
            var joined = string.Join(" ", list.Select(ShellEscape));

            return await AdbServices.RunAdb(deviceSerial, $"shell su -c rm {joined}");
        }

        /// <summary>
        /// Hapus folder beserta isinya secara rekursif (async).
        /// </summary>
        public static async Task<string> DeleteFolderRecursive(string folderPath, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(folderPath)) throw new ArgumentException(nameof(folderPath));
            var inner = $"shell su -c rm -rf {ShellEscape(folderPath)}";
            return await AdbServices.RunAdb(deviceSerial, inner);
        }

        /// <summary>
        /// Copy file/folder di dalam Android (android -> android). Selalu rekursif (async).
        /// </summary>
        public static async Task<string> CopyWithinAndroid(string srcPath, string destPath, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(srcPath)) throw new ArgumentException(nameof(srcPath));
            if (string.IsNullOrWhiteSpace(destPath)) throw new ArgumentException(nameof(destPath));
            var inner = $"shell su -c cp -r {ShellEscape(srcPath)} {ShellEscape(destPath)}";
            return await AdbServices.RunAdb(deviceSerial, inner);
        }

        /// <summary>
        /// Copy file/folder dari Android ke PC (adb pull) (async).
        /// </summary>
        public static async Task<string> PullFromAndroidToPc(string remotePath, string destLocalPath, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(remotePath)) throw new ArgumentException(nameof(remotePath));
            if (string.IsNullOrWhiteSpace(destLocalPath)) throw new ArgumentException(nameof(destLocalPath));

            return await AdbServices.RunAdb(deviceSerial, $"pull {EscapeArgForProcess(remotePath)} {EscapeArgForProcess(destLocalPath)}");
        }

        /// <summary>
        /// Copy file/folder dari PC ke Android (adb push) (async).
        /// </summary>
        public static async Task<string> PushFromPcToAndroid(string localPath, string destRemotePath, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(localPath)) throw new ArgumentException(nameof(localPath));
            if (string.IsNullOrWhiteSpace(destRemotePath)) throw new ArgumentException(nameof(destRemotePath));

            return await AdbServices.RunAdb(deviceSerial, $"push {EscapeArgForProcess(localPath)} {EscapeArgForProcess(destRemotePath)}");
        }

        /// <summary>
        /// Ubah mode (chmod) file atau folder (async).
        /// </summary>
        public static async Task<string> Chmod(string mode, string targetPath, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(mode)) throw new ArgumentException(nameof(mode));
            if (string.IsNullOrWhiteSpace(targetPath)) throw new ArgumentException(nameof(targetPath));

            return await AdbServices.RunAdb(deviceSerial, $"shell su -c chmod {mode} {ShellEscape(targetPath)}");
        }
    }
}
