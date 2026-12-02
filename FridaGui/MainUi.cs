using System.Collections.Concurrent;
using System.ComponentModel;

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

        public MainUi()
        {
            InitializeComponent();
            UiTheme.Apply(this);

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
            try
            {
                panelLeft.Enabled = false;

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
                if (!Directory.Exists(buildPath))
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

                    WriteLog("Download completed");
                }

                var adbPath = Path.GetFullPath(Constants.ADB_FOLDER);
                if (!Directory.Exists(adbPath))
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

                    WriteLog("Download completed");
                }

                QueueLog();
            }
            catch (Exception ex)
            {
                WriteLog(ex.GetAllMessages());
            }
            finally
            {
                panelLeft.Enabled = true;
            }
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
        private void fmnuToolsOptions_Click(object sender, EventArgs e)
        {
            menuTop.ClickMenuToolsOptions();
        }

        private void fmnuFileSaveScript_Click(object sender, EventArgs e)
        {
            menuTop.SaveScript(sender, txtScript);
        }

        private void fmnuFileNewScript_Click(object sender, EventArgs e)
        {
            menuTop.NewScript(tabRight, tabPage1, txtScript);
        }

        private void fmnuFileExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void fmnuFileKill_Click(object sender, EventArgs e)
        {
            menuTop.KillFridaProcess(sender, fridaService, logcatService);
        }

        private async void fmnuHelpInstallFrida_Click(object sender, EventArgs e)
        {
            await menuTop.InstallFridaOnPC(sender, panelLeft);
        }

        private void menuFile_DropDownOpening(object sender, EventArgs e)
        {
            fmnuFileKill.Enabled = fridaService?.IsRunning == true;
        }

        private void fmnuToolsApkTools_Click(object sender, EventArgs e)
        {
            new UiForms.ToolsApkTools().Show();
        }

        private void fmnuHelpSyncVersion_Click(object sender, EventArgs e)
        {
            new UiForms.HelpSyncFrida(WriteLog, fmnuHelpInstallFrida).ShowDialog();
        }

        private async void fmnuToolsDevices_Click(object sender, EventArgs e)
        {
            await RefreshPhone(sender);
        }

        private async Task RefreshPhone(object sender)
        {
            await menuMain.LoadDevices(sender, panelLeft, tv, mnuDevice);
        }

        private void panel1_MouseEnter(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(224, 238, 255);
        }

        private void panel1_MouseLeave(object sender, EventArgs e)
        {
            if (panel1.ClientRectangle.Contains(panel1.PointToClient(Cursor.Position)))
                return;

            panel1.BackColor = Color.FromArgb(239, 246, 255);
        }

        private void fmnuHelpAbout_Click(object sender, EventArgs e)
        {
            Alert.Information("Not yet implemented");
        }
        #endregion

        #region MENU DEVICE
        private async void mnuMainReload_Click(object sender, EventArgs e) => await RefreshPhone(sender);

        private async void mnuDeviceApps_Click(object sender, EventArgs e)
        {
            await menuDevice.GetAllApps(sender, mnuApps);
            menuDevice.FilterTextChanged(txtFilter);
        }

        private async void mnuDeviceRunningApps_Click(object sender, EventArgs e)
        {
            await menuDevice.GetAllRunningApps(sender);
            menuDevice.FilterTextChanged(txtFilter);
        }

        private async void mnuDeviceReboot_Click(object sender, EventArgs e) => await menuDevice.Reboot(sender);

        private async void mnuDeviceFastboot_Click(object sender, EventArgs e) => await menuDevice.RebootBootloader(sender);

        private async void mnuDeviceInfo_Click(object sender, EventArgs e) => await menuDevice.DeviceInfo(sender);

        private async void mnuDeviceFridaInstall_Click(object sender, EventArgs e) => await menuDevice.InstallFridaOnAndroid(sender);

        private async void mnuDeviceStart_Click(object sender, EventArgs e) => await menuDevice.StartOrStopFridaServer(sender, mnuDevice);

        private async void mnuDeviceInstall_Click(object sender, EventArgs e) => await menuDevice.InstallAppOnAndroid(sender);

        private async void mnuDeviceFridaGadget_Click(object sender, EventArgs e) => await menuDevice.DownloadFridaGadget(sender);

        private void txtFilter_TextChanged(object sender, EventArgs e) => menuDevice.FilterTextChanged(sender);

        private async void mnuDevice_Opening(object sender, System.ComponentModel.CancelEventArgs e) => await menuDevice.ContextMenuOpening(sender, e, mnuDevice);

        #endregion

        #region MENU APPS
        private async void mnuAppsSpawn_Click(object sender, EventArgs e)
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
        }

        private async void mnuAppsAttach_Click(object sender, EventArgs e) => await menuApps.Attach(sender);

        private async void mnuAppsUninstall_Click(object sender, EventArgs e) => await menuApps.UninstallApp(sender);

        private async void mnuAppsStart_Click(object sender, EventArgs e) => await menuApps.StartApp(sender, mnuApps);

        private async void mnuAppsPull_Click(object sender, EventArgs e) => await menuApps.PullApp(sender);

        private async void mnuAppsForceStop_Click(object sender, EventArgs e) => await menuApps.ForceStopApp(sender);

        private async void mnuApps_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            await menuApps.ContextMenuOpening(sender, e, mnuApps);
        }

        private async void mnuAppsClear_Click(object sender, EventArgs e)
        {
            if (!Alert.Question("Are you sure want to clear?"))
                return;

            await menuApps.ClearApp(sender);
        }

        private async void mnuAppsPatch_Click(object sender, EventArgs e)
        {
            await menuApps.PatchWithFridaGadget(sender);
        }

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