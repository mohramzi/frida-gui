namespace FridaGui.UiForms
{
    public partial class HelpSyncFrida : Form
    {
        private readonly Action<string, bool> WriteLog;
        private readonly ToolStripMenuItem fmnuHelpInstallFrida;
        private string connectedDeviceSerial;
        private string fridaServerName;
        private string latestFridaVersion;

        public HelpSyncFrida(Action<string, bool> writeLog, ToolStripMenuItem fmnuHelpInstallFrida)
        {
            InitializeComponent();
            UiTheme.Apply(this);
            WriteLog = writeLog;
            this.fmnuHelpInstallFrida = fmnuHelpInstallFrida;
        }

        protected async override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await GetDevicesVersion();
        }

        private async Task GetDevicesVersion()
        {
            btnUpdatePc.Enabled = false;
            btnUpdatePhone.Enabled = false;
            lblPcInstalled.Text = "Checking...";
            lblPhoneInstalled.Text = "Checking...";
            lblPcLatest.Text = "Checking...";
            lblPhoneLatest.Text = "Checking...";

            try
            {
                var options = SettingOptions.Read();
                fridaServerName = options.FridaServerName;

                var release = await GithubRelease.GetLatestRelease();
                latestFridaVersion = release.TagName;
                lblPcLatest.Text = latestFridaVersion;
                lblPhoneLatest.Text = latestFridaVersion;

                var pcVersion = await FridaService.GetFridaLocalVersion();
                lblPcInstalled.Text = string.IsNullOrWhiteSpace(pcVersion) ? "Not installed" : pcVersion;
                btnUpdatePc.Enabled = !string.Equals(pcVersion?.Trim(), latestFridaVersion?.Trim(), StringComparison.OrdinalIgnoreCase);
                fmnuHelpInstallFrida.Enabled = btnUpdatePc.Enabled;

                var devices = await AdbServices.GetDevices();
                if (devices.Count > 1)
                {
                    connectedDeviceSerial = null;
                    lblPhoneTitle.Text = "Android phone — multiple devices detected";
                    lblPhoneInstalled.Text = "Connect only one phone";
                    return;
                }

                connectedDeviceSerial = devices.FirstOrDefault();
                if (string.IsNullOrWhiteSpace(connectedDeviceSerial))
                {
                    lblPhoneTitle.Text = "Android phone — not connected";
                    lblPhoneInstalled.Text = "No phone detected";
                    return;
                }

                var deviceInfo = await InfoDevice.GetDeviceInfo(connectedDeviceSerial);
                var phoneName = string.Join(" ", new[] { deviceInfo.ProductManufacturer, deviceInfo.ProductBrand, deviceInfo.ProductModel }
                    .Where(value => !string.IsNullOrWhiteSpace(value)));
                lblPhoneTitle.Text = string.IsNullOrWhiteSpace(phoneName) ? connectedDeviceSerial : $"{phoneName} ({connectedDeviceSerial})";

                var phoneVersion = await FridaService.GetFridaServerVersion(fridaServerName, connectedDeviceSerial);
                lblPhoneInstalled.Text = string.IsNullOrWhiteSpace(phoneVersion) || phoneVersion.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? "Not installed"
                    : phoneVersion.Trim();
                btnUpdatePhone.Enabled = !string.Equals(phoneVersion?.Trim(), latestFridaVersion?.Trim(), StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                Alert.Error(ex);
            }
        }

        private async void btnUpdatePc_Click(object sender, EventArgs e)
        {
            if (!btnUpdatePc.Enabled)
                return;

            try
            {
                btnUpdatePc.Enabled = false;
                btnUpdatePhone.Enabled = false;

                await FridaService.InstallOrUpdateFridaLocally(message =>
                {
                    WriteLog(message.IsError ? "Error: " + message.Message : message.Message, false);
                });

                Alert.Information("PC Frida update completed. Check the log for details.");
            }
            catch (Exception ex)
            {
                Alert.Error(ex);
            }
            finally
            {
                await GetDevicesVersion();
            }
        }

        private async void btnUpdatePhone_Click(object sender, EventArgs e)
        {
            if (!btnUpdatePhone.Enabled || string.IsNullOrWhiteSpace(connectedDeviceSerial))
                return;

            try
            {
                btnUpdatePc.Enabled = false;
                btnUpdatePhone.Enabled = false;

                await FridaService.InstallOrUpdateFridaServer(fridaServerName, connectedDeviceSerial, message =>
                {
                    WriteLog(message.IsError ? "Error: " + message.Message : message.Message, false);
                });

                Alert.Information("Phone Frida update completed. Check the log for details.");
            }
            catch (Exception ex)
            {
                Alert.Error(ex);
            }
            finally
            {
                await GetDevicesVersion();
            }
        }
    }
}
