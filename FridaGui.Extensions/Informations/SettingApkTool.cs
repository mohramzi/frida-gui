using System.IO;

namespace FridaGui.Extensions.Informations
{
    public class SettingApkTool
    {
        public string KeyStorePassword { get; set; }
        public string KeyStoreOrgUnit { get; set; } = "Mobile";
        public string KeyStoreOrg { get; set; } = "Dev";
        public string KeyStoreCountryCode { get; set; } = "ID";
        public string KeyStoreState { get; set; } = "Jakarta";
        public string KeyStoreLocal { get; set; } = "DKI";

        public static SettingApkTool Read()
        {
            if (!File.Exists(Constants.APKTOOL_SETTING_FILE))
                return new SettingApkTool();

            return BinarySerializer.Read<SettingApkTool>(Constants.APKTOOL_SETTING_FILE);
        }

        public static void Write(SettingApkTool setting)
        {
            if (setting == null)
                return;

            BinarySerializer.Write(Constants.APKTOOL_SETTING_FILE, setting);
        }
    }
}
