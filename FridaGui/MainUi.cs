using System.Collections.Concurrent;
using System.ComponentModel;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace FridaGui
{
    public partial class MainUi : Form
    {
        private FridaServiceLine fridaService;
        private LogcatServiceLine logcatService;

        private MenuTop menuTop;
        private MenuApps menuApps;
        private MenuMain menuMain;
        private MenuDevice menuDevice;

        private readonly ToolStripStatusLabel statusPcIp = new("PC Wi-Fi: checking...");
        private readonly ToolStripStatusLabel statusAdbDevice = new("ADB: checking...");
        private readonly ToolStripStatusLabel statusAndroidIp = new("Android Wi-Fi: —");
        private readonly ToolStripStatusLabel statusFridaPc = new("Frida PC: checking...");
        private readonly ToolStripStatusLabel statusFridaServer = new("Frida server: checking...");
        private readonly ToolStripStatusLabel statusActivity = new("Ready");
        private readonly System.Windows.Forms.Timer activityTimer = new() { Interval = 5000 };
        private string operationStatus;
        private string localFridaVersion;
        private string lastStatusDeviceSerial;
        private int statusRefreshRequestId;
        private int statusRefreshInProgress;

        public MainUi()
        {
            InitializeComponent();
            UiTheme.Apply(this);

            statusActivity.Spring = true;
            statusActivity.TextAlign = ContentAlignment.MiddleRight;
            statusStripMain.SizingGrip = false;
            statusStripMain.Items.AddRange(new ToolStripItem[]
            {
                statusPcIp, new ToolStripStatusLabel { Spring = false, Text = "|" },
                statusAdbDevice, new ToolStripStatusLabel { Spring = false, Text = "|" },
                statusAndroidIp, new ToolStripStatusLabel { Spring = false, Text = "|" },
                statusFridaPc, new ToolStripStatusLabel { Spring = false, Text = "|" },
                statusFridaServer, statusActivity
            });
            statusPcIp.ToolTipText = "IPv4 address of the active Wi-Fi adapter on this PC";
            statusAdbDevice.ToolTipText = "Connected ADB device or selected device serial";
            statusAndroidIp.ToolTipText = "IPv4 address of the Android device Wi-Fi interface";
            statusFridaPc.ToolTipText = "Installed Frida version on this PC";
            statusFridaServer.ToolTipText = "Frida server state and version on the selected device";
            tv.AfterSelect += tv_AfterSelect;
            activityTimer.Tick += ActivityTimer_Tick;
            activityTimer.Start();

            fridaService = new FridaServiceLine();
            logcatService = new LogcatServiceLine();

            menuTop = new MenuTop(WriteLog);
            menuApps = new MenuApps(WriteLog, WriteLogCat, tv, panelLeft, fridaService, logcatService);
            menuMain = new MenuMain(WriteLog);
            menuDevice = new MenuDevice(WriteLog, tv, panelLeft);

        }

        #region LOGGING (no limits)
        private readonly System.Collections.Concurrent.ConcurrentQueue<string> logQueue = new();
        private readonly System.Collections.Concurrent.ConcurrentQueue<string> logcatQueue = new();

        private const int FLUSH_INTERVAL_MS = 100;

        private void FlushLogs(System.Collections.Concurrent.ConcurrentQueue<string> queue, System.Windows.Forms.RichTextBox box)
        {
            if (box.IsDisposed) return;
            if (box.InvokeRequired)
            {
                try { box.BeginInvoke(new System.Action(() => FlushLogs(queue, box))); } catch { /* ignore */ }
                return;
            }

            if (queue.IsEmpty) return;

            bool needClear = false;
            var sb = new System.Text.StringBuilder(8192);

            while (queue.TryDequeue(out var msg))
            {
                if (msg == "__CLR__")
                {
                    needClear = true;
                    sb.Clear();
                    continue;
                }
                sb.AppendLine(msg);
            }

            SuspendDrawing(box);
            try
            {
                if (needClear) box.Clear();

                bool shouldStickToBottom = IsScrolledToBottom(box);

                if (sb.Length > 0)
                    box.AppendText(sb.ToString());

                if (shouldStickToBottom)
                {
                    box.SelectionStart = box.TextLength;
                    box.ScrollToCaret();
                }
            }
            finally
            {
                ResumeDrawing(box);
            }
        }

        // Deteksi apakah sedang di bagian bawah (agar auto-scroll kalau user memang di bawah)
        private static bool IsScrolledToBottom(System.Windows.Forms.RichTextBox tb)
        {
            int firstVisible = (int)SendMessage(tb.Handle, EM_GETFIRSTVISIBLELINE, System.IntPtr.Zero, System.IntPtr.Zero);
            int totalLines = (int)SendMessage(tb.Handle, EM_GETLINECOUNT, System.IntPtr.Zero, System.IntPtr.Zero);
            int approxVisibleLines = System.Math.Max(1, tb.ClientSize.Height / System.Math.Max(1, tb.Font.Height));
            return firstVisible + approxVisibleLines >= totalLines - 1;
        }

        // Redraw control (hindari flicker saat append masal)
        private const int WM_SETREDRAW = 0x000B;
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern System.IntPtr SendMessage(System.IntPtr hWnd, int msg, System.IntPtr wParam, System.IntPtr lParam);

        private static void SuspendDrawing(System.Windows.Forms.Control c) =>
            SendMessage(c.Handle, WM_SETREDRAW, System.IntPtr.Zero, System.IntPtr.Zero);

        private static void ResumeDrawing(System.Windows.Forms.Control c)
        {
            SendMessage(c.Handle, WM_SETREDRAW, (System.IntPtr)1, System.IntPtr.Zero);
            c.Invalidate();
            c.Update();
        }

        // Win32 untuk perhitungan line
        private const int EM_GETFIRSTVISIBLELINE = 0x00CE;
        private const int EM_GETLINECOUNT = 0x00BA;

        // Loop flush – panggil dari Form_Load / OnShown
        private async void QueueLog()
        {
            while (!IsDisposed)
            {
                await System.Threading.Tasks.Task.Delay(FLUSH_INTERVAL_MS);
                FlushLogs(logQueue, txtLog);
                FlushLogs(logcatQueue, txtLogCat);
            }
        }

        public void WriteLog(string log, bool removeOld = false)
        {
            var stackTrace = new StackTrace();
            var callingMethod = stackTrace.GetFrame(1)?.GetMethod();

            string className = callingMethod?.DeclaringType?.FullName;
            string methodName = callingMethod?.Name;

            if (removeOld) logQueue.Enqueue("__CLR__");
            logQueue.Enqueue(log);
        }

        public void WriteLogCat(string log, bool removeOld = false)
        {
            if (removeOld) logcatQueue.Enqueue("__CLR__");
            logcatQueue.Enqueue(log);
        }
        #endregion

        #region NON MENU
        static void FlattenIfSingleRoot(string root)
        {
            var filesAtRoot = Directory.GetFiles(root, "*", SearchOption.TopDirectoryOnly);
            var dirsAtRoot = Directory.GetDirectories(root, "*", SearchOption.TopDirectoryOnly);

            if (filesAtRoot.Length == 0 && dirsAtRoot.Length == 1)
            {
                var inner = dirsAtRoot[0];
                MergeUp(inner, root);
                Directory.Delete(inner, recursive: true);
            }

            static void MergeUp(string sourceDir, string destDir)
            {
                // Pindahkan semua file
                foreach (var file in Directory.GetFiles(sourceDir, "*", SearchOption.TopDirectoryOnly))
                {
                    var name = Path.GetFileName(file);
                    var dest = Path.Combine(destDir, name);
                    if (File.Exists(dest)) File.Delete(dest);
                    File.Move(file, dest);
                }

                // Pindahkan semua subfolder (merge jika sudah ada)
                foreach (var dir in Directory.GetDirectories(sourceDir, "*", SearchOption.TopDirectoryOnly))
                {
                    var name = Path.GetFileName(dir);
                    var destSub = Path.Combine(destDir, name);
                    if (!Directory.Exists(destSub))
                    {
                        Directory.Move(dir, destSub);
                    }
                    else
                    {
                        // merge rekursif
                        MergeUp(dir, destSub);
                        Directory.Delete(dir, recursive: true);
                    }
                }
            }
        }

        protected override async void OnLoad(EventArgs e)
        {
            using var spinner = new LoadingSpinner(this, "Loading...");
            SetOperationStatus("Initializing...");

            try
            {
                spinner.Show(this);
                string exePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

                var apkToolPath = Path.GetFullPath(Constants.APKTOOL_FOLDER);
                if (!Directory.Exists(apkToolPath))
                    Directory.CreateDirectory(apkToolPath);

                tv.MouseDown += (sender, args) => tv.SelectedNode = tv.GetNodeAt(args.X, args.Y);
                tv.ContextMenuStrip = mnuMain;

                if (File.Exists(Constants.FRIDA_SCRIPT_FILE))
                {
                    txtScript.Text = File.ReadAllText(Constants.FRIDA_SCRIPT_FILE);
                }

                await menuTop.CheckFridaVersion(this, fmnuHelpInstallFrida);

                var buildPath = Path.GetFullPath(Constants.BUILD_FOLDER);
                var buildToolsFileCount = Directory.Exists(buildPath) ? Directory.GetFiles(buildPath, "*", SearchOption.TopDirectoryOnly).Length : 0;
                if (!Directory.Exists(buildPath) || buildToolsFileCount == 0)
                {
                    WriteLog("Downloading Android SDK tools..");
                    Directory.CreateDirectory(buildPath);
                    var buildZip = await AndroidSdkDownloader.DownloadBuildTools(exePath);

                    if (File.Exists(buildZip))
                    {
                        Unzipper.UnzipToFolder(buildZip, buildPath);
                        FlattenIfSingleRoot(buildPath);
                        File.Delete(buildZip);
                    }

                    WriteLog("Downloading Android SDK tools completed");
                }

                var adbPath = Path.GetFullPath(Constants.ADB_FOLDER);
                var adbFileCount = Directory.Exists(adbPath) ? Directory.GetFiles(adbPath, "*", SearchOption.TopDirectoryOnly).Length : 0;
                if (!Directory.Exists(adbPath) || adbFileCount == 0)
                {
                    WriteLog("Downloading Android platform tools..");
                    Directory.CreateDirectory(adbPath);
                    var platZip = await AndroidSdkDownloader.DownloadPlatformTools(exePath);

                    if (File.Exists(platZip))
                    {
                        Unzipper.UnzipToFolder(platZip, adbPath);
                        FlattenIfSingleRoot(adbPath);
                        File.Delete(platZip);
                    }

                    WriteLog("Downloading platform tools completed");
                }

                QueueLog();
                await RefreshStatusBar(refreshLocalFrida: true);
            }
            catch (Exception ex)
            {
                spinner.CloseLoading();
                WriteLog(ex.GetAllMessages());
            }
            finally
            {
                spinner.CloseLoading();
                SetOperationStatus(null);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            activityTimer.Stop();
            activityTimer.Dispose();
            base.OnFormClosed(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            try
            {
                var path = Path.GetFullPath("tmp");
                if (Directory.Exists(path))
                    Directory.Delete(path, true);
            }
            catch { }
        }

        #endregion

        #region TOP MENU
        private void fmnuToolsOptions_Click(object sender, EventArgs e) => menuTop.ClickMenuToolsOptions();

        private void fmnuFileSaveScript_Click(object sender, EventArgs e) => menuTop.SaveScript(sender, txtScript);

        private void fmnuFileNewScript_Click(object sender, EventArgs e) => menuTop.NewScript(tabRight, tabPage1, txtScript);

        private void fmnuFileExit_Click(object sender, EventArgs e) => Close();

        private void fmnuFileKill_Click(object sender, EventArgs e) => menuTop.KillFridaProcess(sender, fridaService, logcatService);

        private async void fmnuHelpInstallFrida_Click(object sender, EventArgs e)
        {
            await RunWithStatus("Installing/updating Frida on PC...", async () =>
            {
                await menuTop.InstallFridaOnPC(sender, panelLeft);
                await RefreshStatusBar(refreshLocalFrida: true);
            });
        }

        private void menuFile_DropDownOpening(object sender, EventArgs e) => fmnuFileKill.Enabled = fridaService?.IsRunning == true;

        private void fmnuToolsApkTools_Click(object sender, EventArgs e) => new ToolsApkTools().Show();

        private async void fmnuHelpSyncVersion_Click(object sender, EventArgs e) => await RunWithStatus("Syncing Frida versions...", async () =>
        {
            new HelpSyncFrida(WriteLog, fmnuHelpInstallFrida).ShowDialog(this);
            await RefreshStatusBar(refreshLocalFrida: true);
        });

        private async void fmnuToolsDevices_Click(object sender, EventArgs e) => await RefreshPhone(sender);

        private async Task RefreshPhone(object sender) => await RunWithStatus("Refreshing ADB devices...", async () =>
        {
            await menuMain.LoadDevices(sender, panelLeft, tv, mnuDevice);
            await RefreshStatusBar();
        });

        private void panel1_MouseEnter(object sender, EventArgs e) => panel1.BackColor = Color.FromArgb(224, 238, 255);

        private void panel1_MouseLeave(object sender, EventArgs e)
        {
            if (panel1.ClientRectangle.Contains(panel1.PointToClient(Cursor.Position)))
                return;

            panel1.BackColor = Color.FromArgb(239, 246, 255);
        }

        private async void fmnuHelpUpdatePIP_Click(object sender, EventArgs e) => await RunWithStatus("Updating Python PIP...", async () =>
        {
            new HelpUpdatePip(WriteLog).ShowDialog(this);
        });

        private void fmnuHelpAbout_Click(object sender, EventArgs e) => new AboutForm().ShowDialog(this);

        private async void tv_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var selectedSerial = GetSelectedDeviceSerial();
            if (string.Equals(selectedSerial, lastStatusDeviceSerial, StringComparison.OrdinalIgnoreCase))
                return;

            lastStatusDeviceSerial = selectedSerial;
            await RefreshStatusBar();
        }

        private async void ActivityTimer_Tick(object sender, EventArgs e)
        {
            UpdateActivityStatus();
            await RefreshStatusBar();
        }

        private async Task RefreshStatusBar(bool refreshLocalFrida = false)
        {
            if (Interlocked.Exchange(ref statusRefreshInProgress, 1) != 0)
                return;

            try
            {
                await RefreshStatusBarCore(refreshLocalFrida);
            }
            finally
            {
                Interlocked.Exchange(ref statusRefreshInProgress, 0);
            }
        }

        private async Task RefreshStatusBarCore(bool refreshLocalFrida)
        {
            var requestId = Interlocked.Increment(ref statusRefreshRequestId);
            SetStatusText(statusPcIp, $"PC Wi-Fi: {GetLocalWifiIpv4() ?? "Unavailable"}");

            if (refreshLocalFrida)
            {
                localFridaVersion = await FridaService.GetFridaLocalVersion();
                if (requestId != statusRefreshRequestId)
                    return;
                SetStatusText(statusFridaPc, $"Frida PC Ver: {localFridaVersion ?? "Not installed"}");
            }

            try
            {
                var devices = await AdbServices.GetDevices();
                if (requestId != statusRefreshRequestId)
                    return;

                var selectedSerial = GetSelectedDeviceSerial();
                var deviceSerial = selectedSerial ?? (devices.Count == 1 ? devices[0] : null);
                lastStatusDeviceSerial = selectedSerial;
                if (!string.IsNullOrWhiteSpace(selectedSerial) && !devices.Contains(selectedSerial, StringComparer.OrdinalIgnoreCase))
                {
                    SetStatusText(statusAdbDevice, "ADB: disconnected");
                    deviceSerial = null;
                }
                else if (deviceSerial is not null)
                {
                    SetStatusText(statusAdbDevice, $"ADB: {deviceSerial}");
                }
                else
                {
                    SetStatusText(statusAdbDevice, devices.Count == 0 ? "ADB: disconnected" : $"ADB: {devices.Count} devices");
                }

                if (deviceSerial is null)
                {
                    SetStatusText(statusAndroidIp, "Android Wi-Fi: n/a");
                    SetStatusText(statusFridaServer, "Frida server: n/a");
                    statusFridaServer.ToolTipText = "No connected Android device";
                    return;
                }

                var ipOutput = await CommandPrompt.Run($"adb -s \"{deviceSerial}\" shell ip -o -4 addr show wlan0");
                if (requestId != statusRefreshRequestId)
                    return;
                var ipMatch = Regex.Match(ipOutput ?? string.Empty, @"\binet\s+(\d{1,3}(?:\.\d{1,3}){3})/");
                SetStatusText(statusAndroidIp, ipMatch.Success
                    ? $"Android Wi-Fi: {ipMatch.Groups[1].Value}"
                    : "Android Wi-Fi: unavailable");

                var options = SettingOptions.Read();
                var serverPid = await FridaService.GetFridaServerPid(options.FridaServerName, deviceSerial);
                if (requestId != statusRefreshRequestId)
                    return;
                if (serverPid is null)
                {
                    SetStatusText(statusFridaServer, "Frida server: stopped");
                    statusFridaServer.ToolTipText = "Frida server is not running on the connected device";
                    return;
                }

                var serverVersion = await FridaService.GetFridaServerVersion(options.FridaServerName, deviceSerial);
                if (requestId != statusRefreshRequestId)
                    return;
                var normalizedServerVersion = NormalizeVersion(serverVersion);
                var normalizedPcVersion = NormalizeVersion(localFridaVersion);
                var versionStatus = normalizedServerVersion is null || normalizedPcVersion is null
                    ? "version unknown"
                    : string.Equals(normalizedServerVersion, normalizedPcVersion, StringComparison.OrdinalIgnoreCase) ? "version match" : "version mismatch";

                if (versionStatus.Contains("mismatch", StringComparison.OrdinalIgnoreCase))
                {
                    statusFridaServer.ForeColor = Color.Chocolate;
                }

                SetStatusText(statusFridaServer, $"Frida server: running ({versionStatus})");
                statusFridaServer.ToolTipText = $"Server version: {serverVersion?.Trim() ?? "unknown"}";
            }
            catch (Exception ex)
            {
                if (requestId == statusRefreshRequestId)
                {
                    SetStatusText(statusAdbDevice, "ADB: status unavailable");
                    SetStatusText(statusAndroidIp, "Android Wi-Fi: unavailable");
                    SetStatusText(statusFridaServer, "Frida server: status unavailable");
                    WriteLog("Could not refresh device status: " + ex.GetAllMessages(), false);
                }
            }
        }

        private static string GetLocalWifiIpv4() => NetworkInterface.GetAllNetworkInterfaces()
            .Where(adapter => adapter.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 && adapter.OperationalStatus == OperationalStatus.Up)
            .SelectMany(adapter => adapter.GetIPProperties().UnicastAddresses)
            .Where(address => address.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(address.Address))
            .Select(address => address.Address.ToString())
            .FirstOrDefault();

        private string GetSelectedDeviceSerial()
        {
            var node = tv.SelectedNode;
            while (node?.Parent is not null)
                node = node.Parent;
            return node?.Name;
        }

        private static string NormalizeVersion(string version)
        {
            if (string.IsNullOrWhiteSpace(version))
                return null;

            var match = Regex.Match(version, @"\d+(?:\.\d+)+");
            return match.Success ? match.Value : version.Trim().TrimStart('v', 'V');
        }

        private void SetOperationStatus(string status)
        {
            operationStatus = status;
            UpdateActivityStatus();
        }

        private void UpdateActivityStatus()
        {
            if (statusActivity.IsDisposed)
                return;

            SetStatusText(statusActivity, operationStatus ?? (fridaService?.IsRunning == true ? "Frida session running" : "Ready"));
        }

        private static void SetStatusText(ToolStripStatusLabel label, string text)
        {
            if (!string.Equals(label.Text, text, StringComparison.Ordinal))
                label.Text = text;
        }

        private async Task RunWithStatus(string status, Func<Task> operation)
        {
            SetOperationStatus(status);
            try
            {
                await operation();
            }
            finally
            {
                SetOperationStatus(null);
            }
        }
        #endregion

        #region MENU DEVICE
        private async void mnuMainReload_Click(object sender, EventArgs e) => await RefreshPhone(sender);

        private async void mnuDeviceApps_Click(object sender, EventArgs e)
        {
            await RunWithStatus("Loading installed apps...", async () =>
            {
                using var spinner = new LoadingSpinner(this, "Loading...");
                try
                {
                    spinner.Show(this);
                    await menuDevice.GetAllApps(sender, mnuApps);
                    menuDevice.FilterTextChanged(txtFilter);
                }
                finally
                {
                    spinner.CloseLoading();
                }
            });
        }

        private async void mnuDeviceRunningApps_Click(object sender, EventArgs e) => await RunWithStatus("Loading running apps...", async () =>
        {
            await menuDevice.GetAllRunningApps(sender);
            menuDevice.FilterTextChanged(txtFilter);
        });

        private async void mnuDeviceReboot_Click(object sender, EventArgs e) => await RunWithStatus("Rebooting device...", () => menuDevice.Reboot(sender));

        private async void mnuDeviceFastboot_Click(object sender, EventArgs e) => await RunWithStatus("Rebooting to bootloader...", () => menuDevice.RebootBootloader(sender));

        private async void mnuDeviceInfo_Click(object sender, EventArgs e) => await RunWithStatus("Reading device information...", () => menuDevice.DeviceInfo(sender));

        private async void mnuDeviceFridaInstall_Click(object sender, EventArgs e) => await RunWithStatus("Installing Frida server...", async () =>
        {
            await menuDevice.InstallFridaOnAndroid(sender);
            await RefreshStatusBar();
        });

        private async void mnuDeviceStart_Click(object sender, EventArgs e) => await RunWithStatus("Updating Frida server state...", async () =>
        {
            await menuDevice.StartOrStopFridaServer(sender, mnuDevice);
            await RefreshStatusBar();
        });

        private async void mnuDeviceInstall_Click(object sender, EventArgs e) => await RunWithStatus("Installing app on device...", () => menuDevice.InstallAppOnAndroid(sender));

        private async void mnuDeviceFridaGadget_Click(object sender, EventArgs e) => await RunWithStatus("Downloading Frida gadget...", () => menuDevice.DownloadFridaGadget(sender));

        private void txtFilter_TextChanged(object sender, EventArgs e) => menuDevice.FilterTextChanged(sender);

        private async void mnuDevice_Opening(object sender, System.ComponentModel.CancelEventArgs e) => await menuDevice.ContextMenuOpening(sender, e, mnuDevice);

        #endregion

        #region MENU APPS
        private async void mnuAppsSpawn_Click(object sender, EventArgs e) => await RunWithStatus("Starting Frida session...", async () =>
        {
            var o = SettingOptions.Read();
            var pid = await FridaService.GetFridaServerPid(o.FridaServerName, tv.SelectedNode.Parent.Name);
            if (pid is null)
            {
                Alert.Warning("Frida server is not running. Please start the frida server first.");
                return;
            }

            await menuApps.ClearAppCache(sender);
            await menuApps.Spawn(sender);
        });

        private async void mnuAppsAttach_Click(object sender, EventArgs e) => await RunWithStatus("Attaching Frida session...", () => menuApps.Attach(sender));

        private async void mnuAppsUninstall_Click(object sender, EventArgs e) => await RunWithStatus("Uninstalling app...", () => menuApps.UninstallApp(sender));

        private async void mnuAppsStart_Click(object sender, EventArgs e) => await RunWithStatus("Starting app...", () => menuApps.StartApp(sender, mnuApps));

        private async void mnuAppsPull_Click(object sender, EventArgs e) => await RunWithStatus("Pulling app files...", () => menuApps.PullApp(sender));

        private async void mnuAppsForceStop_Click(object sender, EventArgs e) => await RunWithStatus("Stopping app...", () => menuApps.ForceStopApp(sender));

        private async void mnuApps_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            await menuApps.ContextMenuOpening(sender, e, mnuApps);
        }

        private async void mnuAppsClear_Click(object sender, EventArgs e)
        {
            if (!Alert.Question("Are you sure want to clear?"))
                return;

            await RunWithStatus("Clearing app data...", () => menuApps.ClearApp(sender));
        }

        private async void mnuAppsPatch_Click(object sender, EventArgs e) => await RunWithStatus("Patching app with Frida gadget...", () => menuApps.PatchWithFridaGadget(sender));

        private void mnuDeviceFileExplorer_Click(object sender, EventArgs e)
        {
            //var i = tv.SelectedNode.Tag as InfoApp;
            var n = tv.SelectedNode.Name;
            var form = new FileExplorer(n);
            form.Show();
        }
        #endregion
    }
}