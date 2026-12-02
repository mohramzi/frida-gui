namespace FridaGui.Extensions.Informations
{
    public class InfoApp
    {
        public InfoApp(string packageName, string appName, long? pid)
        {
            PackageName = packageName;
            AppName = appName;
            PID = pid;
        }

        public string PackageName { get; set; }
        public string AppName { get; set; }
        public long? PID { get; set; }
    }
}
