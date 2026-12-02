namespace FridaGui.Extensions.Informations
{
    public class InfoDevice
    {
        // --- Basic Product Info ---
        public string ProductManufacturer { get; set; }
        public string ProductBrand { get; set; }
        public string ProductModel { get; set; }
        public string ProductDevice { get; set; }
        public string ProductBoard { get; set; }

        // --- Android Build Info ---
        public string BuildVersionRelease { get; set; }
        public string BuildVersionSdk { get; set; }
        public string BuildVersionSecurityPatch { get; set; }
        public string BuildDisplayId { get; set; }
        public string BuildFingerprint { get; set; }
        public string BuildVersionIncremental { get; set; }

        // --- Hardware & SoC ---
        public string ProductCpuAbi { get; set; }
        public string ProductCpuAbiList { get; set; }
        public string BoardPlatform { get; set; }
        public string HardwareChipName { get; set; }
        public string SocManufacturer { get; set; }
        public string SocModel { get; set; }
        public string SocName { get; set; }

        // --- System ---
        public string GsmVersionBaseband { get; set; }
        public string MemTotal { get; set; }
        public string Kernel { get; set; }

        // --- Extended Info ---
        public string SerialNumber { get; set; }
        public string Bootloader { get; set; }
        public string BatteryLevel { get; set; }
        public string NetworkOperator { get; set; }
        public string WifiMacAddress { get; set; }
        public string StorageTotal { get; set; }
        public string StorageFree { get; set; }

        // --- Network & IP Info ---
        public string CpuInfo { get; set; }
        public string WifiInfo { get; set; }
        public string IpWifi { get; set; }
        public string IpMobile { get; set; }
        public string RouteInfo { get; set; }

        // --- Security ---
        public string ChipName { get; set; }
        public string SuBinaryPath { get; set; }
        public string Debuggable { get; set; }

        public static async Task<InfoDevice> GetDeviceInfo(string deviceSerial = null)
        {
            string Prefix(string cmd) =>
                deviceSerial == null ? $"adb shell {cmd}" : $"adb -s {deviceSerial} shell {cmd}";

            var info = new InfoDevice();

            // --- Basic Props ---
            async Task<string> Prop(string name)
                => (await CommandPrompt.Run(Prefix($"getprop {name}")))?.Trim() ?? "";

            info.ProductManufacturer = await Prop("ro.product.manufacturer");
            info.ProductBrand = await Prop("ro.product.brand");
            info.ProductModel = await Prop("ro.product.model");
            info.ProductDevice = await Prop("ro.product.device");
            info.ProductBoard = await Prop("ro.product.board");
            info.BuildVersionRelease = await Prop("ro.build.version.release");
            info.BuildVersionSdk = await Prop("ro.build.version.sdk");
            info.BuildVersionSecurityPatch = await Prop("ro.build.version.security_patch");
            info.BuildDisplayId = await Prop("ro.build.display.id");
            info.BuildFingerprint = await Prop("ro.build.fingerprint");
            info.BuildVersionIncremental = await Prop("ro.build.version.incremental");
            info.ProductCpuAbi = await Prop("ro.product.cpu.abi");
            info.ProductCpuAbiList = await Prop("ro.product.cpu.abilist");
            info.BoardPlatform = await Prop("ro.board.platform");
            info.HardwareChipName = await Prop("ro.hardware.chipname");
            info.SocManufacturer = await Prop("ro.soc.manufacturer");
            info.SocModel = await Prop("ro.soc.model");
            info.SocName = await Prop("ro.soc.name");

            // --- Baseband ---
            info.GsmVersionBaseband = await Prop("gsm.version.baseband");

            // --- Memory ---
            info.MemTotal = (await CommandPrompt.Run(Prefix("cat /proc/meminfo | grep MemTotal")))
                ?.Replace("MemTotal:", "").Trim();

            // --- Kernel ---
            info.Kernel = (await CommandPrompt.Run(Prefix("uname -a")))?.Trim();
            if (string.IsNullOrWhiteSpace(info.Kernel))
                info.Kernel = (await CommandPrompt.Run(Prefix("cat /proc/version")))?.Trim();

            // --- Serial & Bootloader ---
            info.SerialNumber = await Prop("ro.serialno");
            info.Bootloader = await Prop("ro.boot.bootloader");

            // --- Battery ---
            string battery = await CommandPrompt.Run(Prefix("dumpsys battery | grep level"));
            if (!string.IsNullOrWhiteSpace(battery))
                info.BatteryLevel = battery.Replace("level:", "").Trim();

            // --- Network Operator ---
            info.NetworkOperator = await Prop("gsm.operator.alpha");

            // --- WiFi Info ---
            info.WifiInfo = await CommandPrompt.Run(Prefix("dumpsys wifi | grep 'SSID'"));
            info.WifiMacAddress = await CommandPrompt.Run(Prefix("cat /sys/class/net/wlan0/address"));
            info.IpWifi = await CommandPrompt.Run(Prefix("getprop dhcp.wlan0.ipaddress"));
            info.IpMobile = await CommandPrompt.Run(Prefix("ip addr show rmnet_data0"));
            info.RouteInfo = await CommandPrompt.Run(Prefix("ip route show"));

            // --- CPU Info ---
            info.CpuInfo = await CommandPrompt.Run(Prefix("cat /proc/cpuinfo"));

            // --- Storage ---
            string df = await CommandPrompt.Run(Prefix("df /data"));
            if (!string.IsNullOrWhiteSpace(df))
            {
                var lines = df.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                if (lines.Length > 1)
                {
                    var parts = lines[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 4)
                    {
                        info.StorageTotal = parts[1];
                        info.StorageFree = parts[3];
                    }
                }
            }

            // --- Security / Root ---
            info.SuBinaryPath = await CommandPrompt.Run(Prefix("which su"));
            info.Debuggable = await Prop("ro.debuggable");

            // --- Chip name (extra) ---
            info.ChipName = await Prop("ro.hardware.chipname");

            return info;
        }

    }
}
