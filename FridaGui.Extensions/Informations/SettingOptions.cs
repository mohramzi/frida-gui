using FridaGui.Extensions;
using System.IO;

namespace FridaGui.Extensions.Informations
{
    public class SettingOptions
    {
        public string FridaServerName { get; set; } = "frida-server";
        public int? FridaPort { get; set; } = null;


        public static SettingOptions Read()
        {
            if (!File.Exists(Constants.OPTIONS_SETTING_FILE))
            {
                return new SettingOptions();
            }

            return BinarySerializer.Read<SettingOptions>(Constants.OPTIONS_SETTING_FILE);
        }

        public static void Write(SettingOptions value)
        {
            if (value == null)
                return;

            if (value.FridaPort == 0)
                value.FridaPort = null;

            BinarySerializer.Write(Constants.OPTIONS_SETTING_FILE, value);
        }
    }
}
