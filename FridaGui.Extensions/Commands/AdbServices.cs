using FridaGui.Extensions.Informations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FridaGui.Extensions.Commands
{
    public class AdbServices
    {
        internal static string BuildAdbPrefix(string deviceSerial) => string.IsNullOrWhiteSpace(deviceSerial) ? "adb" : $"adb -s {deviceSerial}";

        internal static Task<string> RunAdb(string deviceSerial, string arguments, Action<ProcessMessage> subscribe = null)
        {
            var adb = BuildAdbPrefix(deviceSerial);
            var full = $"{adb} {arguments}";
            return CommandPrompt.Run(full, subscribe);
        }

        public static async Task<List<string>> GetDevices()
        {
            var outText = await CommandPrompt.Run("adb devices -l");
            var lines = outText
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .ToList();

            var devices = new List<string>();
            foreach (var line in lines)
            {
                if (line.StartsWith("List of devices", StringComparison.OrdinalIgnoreCase)) continue;
                var parts = line.Split(new[] { '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 1 && string.Equals(parts[1], "device", StringComparison.OrdinalIgnoreCase))
                {
                    devices.Add(parts[0]);
                }
            }
            return devices;
        }

        public static async Task<string> GetDevicesInfoAsFormattedString(string deviceSerial = null)
        {
            var info = await InfoDevice.GetDeviceInfo(deviceSerial);
            var sb = new StringBuilder();

            void Line(string label, string value)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    sb.AppendLine($"  {label,-20}: {value}");
            }

            string Clean(string text, int maxLen = 120)
            {
                if (string.IsNullOrWhiteSpace(text)) return "";
                text = text.Replace("\r", " ").Replace("\n", " ").Trim();
                text = Regex.Replace(text, @"\s+", " "); // hapus spasi ganda
                return text.Length > maxLen ? text.Substring(0, maxLen) + "..." : text;
            }

            string cpuSummary = "";
            if (!string.IsNullOrWhiteSpace(info.CpuInfo))
            {
                var lines = info.CpuInfo.Split('\n');
                var hwLine = lines.FirstOrDefault(l => l.Contains("Hardware", StringComparison.OrdinalIgnoreCase))
                    ?? lines.FirstOrDefault(l => l.Contains("model name", StringComparison.OrdinalIgnoreCase))
                    ?? lines.FirstOrDefault(l => l.Contains("Processor", StringComparison.OrdinalIgnoreCase))
                    ?? lines.FirstOrDefault(l => l.Contains("cpu", StringComparison.OrdinalIgnoreCase));
                cpuSummary = hwLine?.Split(':').LastOrDefault()?.Trim() ?? "";
            }

            string wifiSummary = "";
            if (!string.IsNullOrWhiteSpace(info.WifiInfo))
            {
                var ssidLine = info.WifiInfo.Split('\n').FirstOrDefault(l => l.Contains("SSID"));
                if (!string.IsNullOrWhiteSpace(ssidLine))
                    wifiSummary = ssidLine.Split('=', '"').LastOrDefault()?.Trim();
            }

            string routeSummary = "";
            if (!string.IsNullOrWhiteSpace(info.RouteInfo))
            {
                var routeLine = info.RouteInfo.Split('\n')
                    .FirstOrDefault(l => l.Contains("wlan0")) ?? info.RouteInfo.Split('\n').FirstOrDefault();
                routeSummary = Clean(routeLine, 80);
            }

            string FormatStorage(string val)
            {
                if (string.IsNullOrWhiteSpace(val)) return "";
                if (double.TryParse(val, out double kb))
                {
                    double gb = kb / 1024 / 1024;
                    return $"{gb:F2} GB";
                }
                return val;
            }

            string FormatMemoryToGB(string memInfo)
            {
                if (string.IsNullOrWhiteSpace(memInfo)) return "";
                // Extract number from text. "MemTotal: 7854812 kB" → 7854812
                var match = Regex.Match(memInfo, @"\d+");
                if (match.Success && double.TryParse(match.Value, out double kb))
                {
                    double gb = kb / 1024 / 1024;
                    return $"{gb:F2} GB";
                }
                return memInfo.Trim();
            }

            sb.AppendLine("🧭  === DEVICE INFORMATION ===");
            Line("Manufacturer", info.ProductManufacturer);
            Line("Brand", info.ProductBrand);
            Line("Model", info.ProductModel);
            Line("Device", info.ProductDevice);
            Line("Board", info.ProductBoard);
            sb.AppendLine();

            sb.AppendLine("🤖  === ANDROID BUILD ===");
            Line("Android Version", info.BuildVersionRelease);
            Line("SDK Level", info.BuildVersionSdk);
            Line("Security Patch", info.BuildVersionSecurityPatch);
            Line("Build Display ID", info.BuildDisplayId);
            Line("Fingerprint", info.BuildFingerprint);
            Line("Incremental", info.BuildVersionIncremental);
            sb.AppendLine();

            sb.AppendLine("💻  === HARDWARE INFO ===");
            Line("CPU", cpuSummary);
            Line("CPU ABI", info.ProductCpuAbi);
            Line("Platform", info.BoardPlatform);
            Line("Chip Name", info.HardwareChipName);
            Line("SOC Manufacturer", info.SocManufacturer);
            Line("SOC Model", info.SocModel);
            sb.AppendLine();

            sb.AppendLine("⚙️  === SYSTEM ===");
            Line("Baseband", info.GsmVersionBaseband);
            Line("RAM", FormatMemoryToGB(info.MemTotal));
            Line("Kernel", Clean(info.Kernel, 100));
            sb.AppendLine();

            sb.AppendLine("🌐  === NETWORK ===");
            Line("Network Operator", info.NetworkOperator);
            Line("WiFi SSID", wifiSummary);
            Line("WiFi MAC", info.WifiMacAddress);
            Line("IP (WiFi)", info.IpWifi);
            Line("Route", routeSummary);
            sb.AppendLine();

            sb.AppendLine("💾🔋 === STORAGE & POWER ===");
            Line("Battery Level", info.BatteryLevel);
            Line("Storage Total", FormatStorage(info.StorageTotal));
            Line("Storage Free", FormatStorage(info.StorageFree));
            sb.AppendLine();

            sb.AppendLine("🔒  === SECURITY ===");
            Line("Root (su path)", Clean(info.SuBinaryPath));
            Line("Debuggable", info.Debuggable);
            sb.AppendLine();

            return sb.ToString();
        }

        static List<InfoApp> ParsePsOutput(string output)
        {
            var apps = new List<InfoApp>();
            if (string.IsNullOrWhiteSpace(output))
                return apps;

            var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                if (line.StartsWith("PID") || line.StartsWith("-") || string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (parts.Count < 2) continue;

                var pid = parts[0];
                var packageName = parts[^1]; // last element
                var appName = string.Join(" ", parts.Skip(1).Take(parts.Count - 2));

                long? id = pid == "-" ? null : long.Parse(parts[0]);

                apps.Add(new InfoApp(packageName, appName, id));
            }

            return apps;
        }

        public static async Task<(string error, List<InfoApp> result)> GetInstalledApps(string serial = null)
        {
            var results = await FridaService.Run("frida-ps -ai", serial);
            if (results.Contains("\r") || results.Contains("\n"))
                return (null, ParsePsOutput(results));

            return (results, []);
        }

        public static async Task<(string error, List<InfoApp> result)> GetRunningApps(string command, string serial)
        {
            var results = await FridaService.Run("frida-ps -a", serial);
            if (results.Contains("\r") || results.Contains("\n"))
                return (null, ParsePsOutput(results));

            return (results, []);
        }

        public static async Task<long?> GetPid(string package, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(package)) throw new ArgumentException(nameof(package));

            var outPidof = await RunAdb(deviceSerial, $"shell pidof {package}");

            if (!string.IsNullOrWhiteSpace(outPidof))
            {
                var first = outPidof.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                if (long.TryParse(first, out var parsedPid))
                    return parsedPid;
            }

            string fridaCmd = string.IsNullOrWhiteSpace(deviceSerial)
                ? "frida-ps -Uai"
                : $"frida-ps -Uai -D \"{deviceSerial}\"";

            var fridaOutput = await CommandPrompt.Run(fridaCmd) ?? string.Empty;

            var lineRegex = new Regex(@"^\s*(\d+)\s+(.+?)\s{2,}(\S+)\s*$", RegexOptions.Compiled | RegexOptions.Multiline);
            foreach (Match m in lineRegex.Matches(fridaOutput))
            {
                var id = m.Groups[3].Value.Trim();
                if (string.Equals(id, package, StringComparison.OrdinalIgnoreCase))
                {
                    if (long.TryParse(m.Groups[1].Value, out var pid))
                        return pid;
                }
            }

            return null;
        }

        public static async Task<long?> StartApp(string package, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(package)) throw new ArgumentException(nameof(package));

            var startr = RunAdb(deviceSerial, $"shell monkey -p {package} -c android.intent.category.LAUNCHER 1"); // returns stdout/stderr
            var iteration = 0;
            while (iteration < 10)
            {
                iteration++;

                await Task.Delay(1500);
                var pid = await GetPid(package, deviceSerial);
                if (pid != null)
                {
                    return pid;
                }
            }

            return null;
        }

        public static async Task<string> StopApp(long pid, string deviceSerial = null)
        {
            if (pid == 0) throw new ArgumentException(nameof(pid));

            return await RunAdb(deviceSerial, $"shell su -c \"kill {pid}\"");
        }

        public static async Task<string> Chmod(long chmod, string filePath, string deviceSerial = null)
        {
            if (chmod == 0) throw new ArgumentException(nameof(chmod));

            return await RunAdb(deviceSerial, $"shell su -c \"chmod {chmod} {filePath}\"");
        }

        public static async Task<string> ForceStopApp(string package, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(package)) throw new ArgumentException(nameof(package));

            return await RunAdb(deviceSerial, $"shell su -c \"am force-stop {package}\"");
        }

        public static async Task<string> ClearApp(string package, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(package)) throw new ArgumentException(nameof(package));

            return await RunAdb(deviceSerial, $"shell su -c \"pm clear {package}\"");
        }

        public static async Task<string> ClearAppCache(string package, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(package)) throw new ArgumentException(nameof(package));

            string cmd =
                $"shell su -c " +
                $"\"rm -rf /data/data/{package}/cache/*; " +
                $"rm -rf /data/data/{package}/code_cache/*; " +
                $"rm -rf /sdcard/Android/data/{package}/cache/*; " +
                $"rm -rf /storage/emulated/0/Android/data/{package}/cache/*\"";

            return await RunAdb(deviceSerial, cmd);
        }

        public static async Task<string> UninstallApp(string package, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(package)) throw new ArgumentException(nameof(package));

            return await RunAdb(deviceSerial, $"uninstall {package}");
        }

        public static async Task<string> Install(List<string> fileNames, string deviceSerial = null)
        {
            if (fileNames == null || fileNames.Count == 0)
                throw new ArgumentException(nameof(fileNames));

            var quotedFiles = fileNames
                .Select(f => $"\"{(f ?? string.Empty).Replace("\"", "\\\"")}\"")
                .ToList();

            string cmd;
            if (quotedFiles.Count == 1)
            {
                cmd = $"install {quotedFiles[0]}";
            }
            else
            {
                cmd = $"install-multiple {string.Join(" ", quotedFiles)}";
            }

            return await RunAdb(deviceSerial, cmd);
        }

        public static async Task<string> Reboot(string deviceSerial = null)
        {
            return await RunAdb(deviceSerial, "reboot");
        }

        public static async Task<string> RebootBootloader(string deviceSerial = null)
        {
            return await RunAdb(deviceSerial, "reboot fastboot");
        }

        public static async Task<string> PushFile(string localPath, string remotePath, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(localPath)) throw new ArgumentException(nameof(localPath));
            if (string.IsNullOrWhiteSpace(remotePath)) throw new ArgumentException(nameof(remotePath));
            if (!File.Exists(localPath)) throw new FileNotFoundException("Local file does not exist.", localPath);

            return await RunAdb(deviceSerial, $"push {QuotePath(localPath)} {QuotePath(remotePath)}");
        }

        private static string QuotePath(string s)
        {
            if (string.IsNullOrEmpty(s)) return "\"\"";
            if (s.StartsWith("\"") && s.EndsWith("\"")) return s;
            return $"\"{s}\"";
        }

        public static async Task<(string path, string logs)> PullAppFile(string package, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(package))
                throw new ArgumentException(nameof(package));


            string apkPathsResult = await RunAdb(deviceSerial, $"shell su -c \"pm path {package}\"");

            if (string.IsNullOrWhiteSpace(apkPathsResult) || !apkPathsResult.Contains("package:"))
                throw new Exception($"No APK files found for {package}");

            string[] apkPaths = apkPathsResult.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

            string currentDir = Directory.GetCurrentDirectory();
            string outputDir = Path.Combine(currentDir, "apks", package);
            Directory.CreateDirectory(outputDir);

            string allResults = "";

            foreach (var line in apkPaths)
            {
                string apkPath = line.Replace("package:", "").Trim();
                string fileName = Path.GetFileName(apkPath); // e.g base.apk / split_config.en.apk
                string outputFile = Path.Combine(outputDir, fileName);

                string result = await RunAdb(deviceSerial, $"pull \"{apkPath}\" \"{outputFile}\"");
                allResults += result + Environment.NewLine;
            }

            return (outputDir, allResults);
        }
    }
}
