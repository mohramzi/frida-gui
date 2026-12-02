namespace FridaGui.Menus
{
    internal class MenuApps
    {
        Action<string, bool> WriteLog;
        Action<string, bool> WriteLogCat;
        TreeView tv;
        Panel panelLeft;
        bool isMenuOpening = false;
        FridaServiceLine fridaService;
        LogcatServiceLine logcatService;

        internal MenuApps(Action<string, bool> writeLog, Action<string, bool> writeLogCat, TreeView tv, Panel panelLeft, FridaServiceLine fridaService, LogcatServiceLine logcatService)
        {
            this.WriteLog = writeLog;
            this.tv = tv;
            this.panelLeft = panelLeft;
            WriteLogCat = writeLogCat;
            this.fridaService = fridaService;
            this.logcatService = logcatService;


            fridaService.LineReceived += OnFridaServiceLineReceived;
            logcatService.LineReceived += OnLogcatServiceLineReceived;
            logcatService.ErrorReceived += OnLogcatServiceLineReceived;
        }

        private void OnFridaServiceLineReceived(string line) => WriteLog(line, false);

        private void OnLogcatServiceLineReceived(string line) => WriteLogCat(line, false);

        internal async Task ContextMenuOpening(object sender, System.ComponentModel.CancelEventArgs e, ContextMenuStrip mnuApps)
        {
            if (tv.SelectedNode == null) return;
            if (isMenuOpening) return;

            e.Cancel = true;

            try
            {
                isMenuOpening = true;

                Point cursorPosition = Cursor.Position;

                var pid = await AdbServices.GetPid(tv.SelectedNode.Name, tv.SelectedNode.Parent.Name);
                if (pid == null)
                {
                    mnuApps.Items["mnuAppsStart"].Image = Resources.start_blue;
                    mnuApps.Items["mnuAppsStart"].Text = "Start";
                }
                else
                {
                    mnuApps.Items["mnuAppsStart"].Image = Resources.stop_red;
                    mnuApps.Items["mnuAppsStart"].Text = "Close";
                }

                mnuApps.Show(cursorPosition);
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                isMenuOpening = false;
            }
        }

        internal async Task Spawn(object sender)
        {
            if (tv.SelectedNode == null) return;

            if (fridaService?.IsRunning ?? false)
            {
                WriteLog("Frida process is already running.", false);
                return;
            }

            try
            {
                panelLeft.Enabled = false;
                var selectedNode = tv.SelectedNode;
                var appInfo = selectedNode.Tag as InfoApp;
                var package = selectedNode.Name;
                var device = selectedNode.Parent.Name;

                await logcatService.ClearLog(device);

                WriteLogCat($"Logcat for {appInfo.PackageName} started", true);

                var o = SettingOptions.Read();
                var fridaPort = o.FridaPort ?? 0;
                Task fridaTask = null;

                string argsCommon = $"-l {Constants.FRIDA_SCRIPT_FILE} -f {appInfo.PackageName}";

                if (fridaPort > 0)
                {
                    var cmd = $"frida -H 127.0.0.1:{fridaPort} {argsCommon}";
                    fridaTask = fridaService.Run(cmd, null);
                }
                else
                {
                    var cmd = $"frida {argsCommon}";
                    fridaTask = fridaService.Run(cmd, device);
                }

                WriteLog($"Spawning {appInfo.PackageName}", true);

                await Task.Delay(2000);

                _ = logcatService.Run(package, device);

                await fridaTask;
                logcatService.Kill();

                //await fridaTask.ContinueWith(fridaTaskCompleted =>
                //{
                //    this.Invoke((MethodInvoker)delegate
                //    {
                //        logcatService.Kill();
                //        panelLeft.Enabled = true;
                //        WriteLog("Session has ended.");
                //    });

                //    if (fridaTaskCompleted.IsFaulted)
                //    {
                //        var error = fridaTaskCompleted.Exception.InnerException;
                //        WriteLog($"Frida task failed: {error.Message}");
                //    }
                //});
            }
            catch (Exception ex)
            {
                fridaService?.Kill();
                logcatService?.Kill();
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }

        internal async Task Attach(object sender)
        {
            if (tv.SelectedNode == null) return;

            if (fridaService?.IsRunning ?? false)
            {
                WriteLog("Frida process is already running.", false);
                return;
            }

            try
            {
                panelLeft.Enabled = false;
                var selectedNode = tv.SelectedNode;
                var appInfo = selectedNode.Tag as InfoApp;
                var package = selectedNode.Name;
                var device = selectedNode.Parent.Name;

                var appPid = await AdbServices.GetPid(package, device);
                appInfo.PID = appPid;

                if (appPid is null)
                {
                    if (!Alert.Question($"{appInfo.AppName} ({package}) is not running. Run it now?"))
                        return;

                    var pid = await AdbServices.StartApp(package, device);
                    if (pid != null)
                    {
                        appInfo.PID = pid;
                        string baseText = Regex.Replace(selectedNode.Text, @"\s*\(\d+\)$", "");
                        selectedNode.Text = $"{baseText} ({pid})";
                    }
                    else
                    {
                        WriteLog("Fail to start current application", false);
                        return;
                    }
                }

                var cmd = $"frida -l {Constants.FRIDA_SCRIPT_FILE} -p {appInfo.PID}";

                await logcatService.ClearLog(device);

                WriteLog($"Attaching {package}", true);

                Task fridaTask = fridaService.Run(cmd, device);

                await Task.Delay(2000);

                _ = logcatService.Run(package, device);

                await fridaTask;
                logcatService.Kill();
            }
            catch (Exception ex)
            {
                fridaService?.Kill();
                logcatService?.Kill();
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }

        internal async Task UninstallApp(object sender)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                if (!Alert.Question("Are you sure want to uninstall?"))
                    return;

                panelLeft.Enabled = false;
                var appInfo = tv.SelectedNode.Tag as InfoApp;
                var log = await AdbServices.UninstallApp(appInfo.PackageName);

                if (log.Equals("Success", StringComparison.OrdinalIgnoreCase))
                    tv.SelectedNode.Remove();

                WriteLog($"Uninstalling {appInfo.AppName} ({appInfo.PackageName}): {log}", false);
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }

        internal async Task StartApp(object sender, ContextMenuStrip mnuApps)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;
                var node = tv.SelectedNode;
                var info = node.Tag as InfoApp;

                var pid = await AdbServices.GetPid(node.Name, node.Parent.Name);
                if (pid == null)
                {
                    pid = await AdbServices.StartApp(node.Name, node.Parent.Name);
                    if (pid == null)
                    {
                        WriteLog($"Fail to start {info.AppName} ({info.PackageName})", false);
                        return;
                    }

                    mnuApps.Items["mnuAppsStart"].Text = "Close";

                    info.PID = pid;
                    node.Text += $" ({pid})";
                    WriteLog($"App {info.AppName} ({info.PackageName}) started with PID {pid}", false);
                }
                else
                {
                    if (!Alert.Question($"Are you sure want to close {info.AppName}?"))
                        return;

                    var log = await AdbServices.StopApp(pid.Value, node.Parent.Name);
                    if (string.IsNullOrWhiteSpace(log))
                        WriteLog($"App {info.AppName} ({info.PackageName}) with PID {pid} stopped", false);
                    else
                        WriteLog(log, false);

                    mnuApps.Items["mnuAppsStart"].Text = "Start";

                    string result = Regex.Replace(node.Text, @"\s*\([^)]*\)\s*\.?$", "").Trim();
                    node.Text = result;

                    mnuApps.Items["mnuAppsStart"].Text = "Start";
                }
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }

        internal async Task PullApp(object sender)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;
                var node = tv.SelectedNode;
                var info = node.Tag as InfoApp;

                WriteLog($"Pulling {info.AppName} ({info.PackageName}) file(s)...", false);

                var result = await AdbServices.PullAppFile(node.Name, node.Parent.Name);

                WriteLog(result.logs, false);

                Process.Start(new ProcessStartInfo()
                {
                    FileName = result.path,
                    UseShellExecute = true,
                    Verb = "open"
                });
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }

        internal async Task ForceStopApp(object sender)
        {
            if (tv.SelectedNode == null) return;

            if (!Alert.Question("Are you sure want to force stop?"))
                return;

            try
            {
                panelLeft.Enabled = false;
                var node = tv.SelectedNode;
                var info = node.Tag as InfoApp;

                var log = await AdbServices.ForceStopApp(node.Name, node.Parent.Name);
                WriteLog(log, false);
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }

        internal async Task ClearApp(object sender)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;
                var node = tv.SelectedNode;
                var info = node.Tag as InfoApp;

                var log = await AdbServices.ClearApp(node.Name, node.Parent.Name);
                WriteLog(log, false);
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }

        internal async Task ClearAppCache(object sender)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;
                var node = tv.SelectedNode;
                var info = node.Tag as InfoApp;

                var log = await AdbServices.ClearAppCache(node.Name, node.Parent.Name);
                WriteLog(log, false);
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }

        internal async Task PatchWithFridaGadget(object sender)
        {
            if (tv.SelectedNode == null) return;

            if (!Alert.Question("Are you sure want to path with Frida-Gadget?"))
                return;

            try
            {
                WriteLog("Patching..", true);
                panelLeft.Enabled = false;
                var node = tv.SelectedNode;
                var info = node.Tag as InfoApp;
                var package = node.Name;
                var device = node.Parent.Name;
                var sg = SettingApkTool.Read();

                var frida = new FridaGadget();
                frida.ProcessStarted += (message, message2) =>
                {
                    WriteLog(message, false);
                };

                frida.ProcessExited += (exitcode) =>
                {
                    WriteLog(exitcode.ToString(), false);
                };

                frida.ErrorReceived += (message) =>
                {
                    WriteLog(message, false);
                };

                frida.OutputReceived += (message) =>
                {
                    WriteLog(message, false);
                };

                var result = await frida.PatchWithFridaGadget(package, device);
                if (result.Items?.ElementAtOrDefault(0)?.CompileExitCode != 0)
                {
                    Alert.Warning($"Patching failed");
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = result.FilePath,
                        UseShellExecute = true,
                        Verb = "open"
                    });
                }
                else
                {
                    var uninstall = await AdbServices.UninstallApp(package);
                    WriteLog($"Uninstalling {package} {uninstall}", false);
                    if (uninstall.Contains("Success", StringComparison.OrdinalIgnoreCase))
                    {
                        var install = await AdbServices.Install(result.FileNames, device);
                        WriteLog($"Reinstalling patched app {package} {install}", false);
                        Alert.Information("All done!");
                    }
                }
            }
            catch (Exception ex)
            {

                WriteLog($"Error: {ex.GetAllMessages()}", false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }
    }
}
