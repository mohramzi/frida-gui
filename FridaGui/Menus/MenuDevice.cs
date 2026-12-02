namespace FridaGui.Menus
{
    internal class MenuDevice
    {
        Action<string, bool> WriteLog;
        private TreeView backupTreeView;
        private TreeView tv;
        private Panel panelLeft;
        bool isMenuOpening = false;
        private const int TargetLevel = 1;

        internal MenuDevice(Action<string, bool> writeLog, TreeView tv, Panel panelLeft)
        {
            this.WriteLog = writeLog;
            this.tv = tv;
            this.panelLeft = panelLeft;
        }

        #region TREEVIEW FILTERING
        internal void FilterTextChanged(object sender)
        {
            if (backupTreeView == null || backupTreeView.Nodes.Count == 0)
                return;

            var txtFilter = sender as TextBox;
            string filter = (txtFilter?.Text ?? string.Empty).Trim();

            tv.BeginUpdate();
            try
            {
                tv.Nodes.Clear();

                if (string.IsNullOrEmpty(filter))
                {
                    // restore full tree dari snapshot
                    foreach (TreeNode node in backupTreeView.Nodes)
                        tv.Nodes.Add((TreeNode)node.Clone());
                }
                else
                {
                    foreach (TreeNode node in backupTreeView.Nodes)
                    {
                        var filtered = FilterNodeAtLevel(node, filter, TargetLevel);
                        if (filtered != null)
                            tv.Nodes.Add(filtered);
                    }
                }

                tv.ExpandAll();
            }
            finally
            {
                tv.EndUpdate();
            }
        }

        internal TreeNode FilterNodeAtLevel(TreeNode node, string filter, int targetLevel)
        {
            // Parent (level < target): teruskan ke child
            if (node.Level < targetLevel)
            {
                var newNode = (TreeNode)node.Clone();
                newNode.Nodes.Clear();

                foreach (TreeNode child in node.Nodes)
                {
                    var kept = FilterNodeAtLevel(child, filter, targetLevel);
                    if (kept != null)
                        newNode.Nodes.Add(kept);
                }

                // Penting: BALIKIN parent walau tanpa child,
                // supaya saat ga ada match, level-2 hilang tapi level-0/1 tetap ada.
                return newNode;
            }

            // Tepat di level target: test match
            if (node.Level == targetLevel)
            {
                bool match = node.Text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
                if (match)
                {
                    // Match di level-2 -> tampilIn node sama subtree tanpa filter child.
                    return (TreeNode)node.Clone();
                }
                // Tidak match -> hide node level-2 ini
                return null;
            }

            // Level > target: gak dipake (anak hanya ikut saat parent level-2 match)
            return null;
        }

        internal TreeView CloneTree(TreeView source)
        {
            var clone = new TreeView();
            // Penting: copy ImageList agar icon konsisten & tidak menyebabkan redraw aneh
            clone.ImageList = source.ImageList;

            foreach (TreeNode node in source.Nodes)
                clone.Nodes.Add((TreeNode)node.Clone());
            return clone;
        }
        #endregion

        internal async Task ContextMenuOpening(object sender, System.ComponentModel.CancelEventArgs e, ContextMenuStrip mnuDevice)
        {
            if (tv.SelectedNode == null) return;
            if (isMenuOpening) return;

            e.Cancel = true;

            try
            {
                isMenuOpening = true;

                Point cursorPosition = Cursor.Position;

                var o = SettingOptions.Read();

                var pid = await FridaService.GetFridaServerPid(o.FridaServerName, tv.SelectedNode.Name);
                if (pid == null)
                {
                    mnuDevice.Items["mnuDeviceStart"].Image = Resources.start;
                    mnuDevice.Items["mnuDeviceStart"].Text = "Start Frida";
                }
                else
                {
                    mnuDevice.Items["mnuDeviceStart"].Image = Resources.stop;
                    mnuDevice.Items["mnuDeviceStart"].Text = "Stop Frida";
                }

                mnuDevice.Show(cursorPosition);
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

        internal async Task GetAllApps(object sender, ContextMenuStrip mnuApps)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;

                var version = await FridaService.GetFridaLocalVersion();
                if (version == null)
                {
                    WriteLog("Frida not installed.", false);
                    return;
                }

                var deviceNode = tv.SelectedNode;
                var deviceSerial = deviceNode.Name;

                // Ambil data apps
                var apps = await AdbServices.GetInstalledApps(deviceSerial);
                if (apps.error != null)
                {
                    WriteLog(apps.error, false);
                    return;
                }

                // Siapkan node aplikasi di memori (tanpa menggambar ke tv)
                var appNodes = new List<TreeNode>();
                foreach (var app in apps.result.OrderBy(x => x.AppName))
                {
                    var node = new TreeNode
                    {
                        Name = app.PackageName,
                        Text = app.PID == null ? app.AppName : $"{app.AppName} ({app.PID})",
                        ImageIndex = 1,
                        SelectedImageIndex = 1,
                        Tag = app,
                        ContextMenuStrip = mnuApps
                    };
                    appNodes.Add(node);
                }

                // Bangun snapshot dari tree saat ini lalu injeksikan anak-anak device yang baru
                var snapshot = CloneTree(tv);
                var targetInSnapshot = snapshot.Nodes.Find(deviceSerial, true).FirstOrDefault();
                if (targetInSnapshot != null)
                {
                    targetInSnapshot.Nodes.Clear();
                    targetInSnapshot.Nodes.AddRange(appNodes.ToArray());
                    targetInSnapshot.ExpandAll();
                }

                // Jadikan snapshot sebagai sumber "penuh" untuk filtering
                backupTreeView = snapshot;

                // Penting: JANGAN menyentuh tv di sini. Biarkan FilterTextChanged yang render.
                // (Pemanggil kamu sudah memanggil FilterTextChanged(txtFilter) setelah await)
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

        internal async Task GetAllRunningApps(object sender)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;

                var version = await FridaService.GetFridaLocalVersion();
                if (version == null)
                {
                    WriteLog("Frida not installed.", false);
                    return;
                }

                var deviceNode = tv.SelectedNode;
                var deviceSerial = deviceNode.Name;

                var apps = await AdbServices.GetRunningApps(deviceSerial, deviceSerial);
                if (apps.error != null)
                {
                    WriteLog(apps.error, false);
                    return;
                }

                // Siapkan node aplikasi di memori
                var appNodes = new List<TreeNode>();
                foreach (var app in apps.result)
                {
                    var node = new TreeNode
                    {
                        Name = app.PackageName,
                        Text = app.PID == null ? app.AppName : $"{app.AppName}<{app.PID}>",
                        ImageIndex = 1,
                        SelectedImageIndex = 1,
                    };
                    appNodes.Add(node);
                }

                // Bangun snapshot lalu injeksikan node yang baru
                var snapshot = CloneTree(tv);
                var targetInSnapshot = snapshot.Nodes.Find(deviceSerial, true).FirstOrDefault();
                if (targetInSnapshot != null)
                {
                    targetInSnapshot.Nodes.Clear();
                    targetInSnapshot.Nodes.AddRange(appNodes.ToArray());
                    targetInSnapshot.ExpandAll();
                }

                // Jadikan snapshot sebagai sumber "penuh" untuk filtering
                backupTreeView = snapshot;

                // Biarkan FilterTextChanged yang menggambar ke tv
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

        internal async Task Reboot(object sender)
        {
            if (tv.SelectedNode == null) return;

            if (!Alert.Question("Are you sure want to reboot your device?"))
                return;

            try
            {
                var log = await AdbServices.Reboot(tv.SelectedNode.Name);
                WriteLog(log, false);
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
        }

        internal async Task RebootBootloader(object sender)
        {
            if (tv.SelectedNode == null) return;

            if (!Alert.Question("Are you sure want to reboot bootloader your device?"))
                return;

            try
            {
                var log = await AdbServices.RebootBootloader(tv.SelectedNode.Name);
                WriteLog(log, false);
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
        }

        internal async Task DeviceInfo(object sender)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;
                var selectedNode = tv.SelectedNode;
                var serial = selectedNode.Name;
                WriteLog($"Device Serial: {serial}\r\n", false);
                var formatted = await AdbServices.GetDevicesInfoAsFormattedString(serial);
                WriteLog(formatted, false);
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

        internal async Task InstallFridaOnAndroid(object sender)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;

                if (!Alert.Question("Existing frida file will be removed if any.\r\nAre sure want to install/upgrade?"))
                    return;

                var o = SettingOptions.Read();
                var fridaServerName = o.FridaServerName;
                var deviceSerial = tv.SelectedNode.Name;

                var fridaRelease = await GithubRelease.GetLatestRelease();
                var latestVersion = fridaRelease.TagName;

                var serverVersion = await FridaService.GetFridaServerVersion(fridaServerName, deviceSerial);
                if (serverVersion is not null)
                {
                    if (serverVersion == latestVersion)
                    {
                        Alert.Information($"You are using the latest version {serverVersion}");
                        return;
                    }

                    if (!Alert.Question($"Current Frida version {serverVersion}. Are you sure want to update to {latestVersion}?"))
                        return;
                }
                else
                {
                    if (!Alert.Question($"Are you sure want to install Frida {latestVersion} on {deviceSerial} device?"))
                        return;
                }


                await FridaService.InstallOrUpdateFridaServer(fridaServerName, deviceSerial, s =>
                {
                    if (s.IsError)
                        WriteLog("Error: " + s.Message, false);
                    else
                        WriteLog(s.Message, false);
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

        internal async Task StartOrStopFridaServer(object sender, ContextMenuStrip mnuDevice)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;

                var version = await FridaService.GetFridaLocalVersion();
                if (version == null)
                {
                    WriteLog("Frida is not installed locally.", false);
                    return;
                }

                var o = SettingOptions.Read();
                var fridaName = o.FridaServerName;
                var fridaPort = o.FridaPort ?? 0;
                var device = tv.SelectedNode.Name;

                var fridaServerExist = await FridaService.CheckIfFridaServerExist(fridaName, device);
                if (!fridaServerExist)
                {
                    WriteLog($"Frida server named {fridaName} is not installed on target device.", false);
                    return;
                }

                var pid = await FridaService.GetFridaServerPid(fridaName, device);
                if (pid == null)
                {
                    if (fridaPort > 0)
                        pid = await FridaService.StartFridaServer(fridaName, fridaPort, device);
                    else
                        pid = await FridaService.StartFridaServer(fridaName, device);

                    if (pid != null)
                    {
                        mnuDevice.Items["mnuDeviceStart"].Text = "Stop Frida";
                        WriteLog($"Frida started. PID {pid}", false);
                    }
                    else
                    {
                        WriteLog($"Failed to start frida", false);
                    }
                }
                else
                {
                    var stop = await FridaService.StopFridaServer(fridaName, device);
                    if (stop.success)
                    {
                        WriteLog($"Frida with pid {pid} stopped", false);
                        mnuDevice.Items["mnuDeviceStart"].Text = "Start Frida";
                    }
                    else
                    {
                        WriteLog(stop.message, false);
                    }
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

        internal async Task InstallAppOnAndroid(object sender)
        {
            if (tv.SelectedNode == null) return;

            var device = tv.SelectedNode.Name;

            try
            {
                panelLeft.Enabled = false;

                using (var ofd = new OpenFileDialog())
                {
                    ofd.Filter = "APK files (*.apk)|*.apk";
                    ofd.Multiselect = true;
                    ofd.Title = "Choose .apk file(s) to install";

                    if (ofd.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    var fileNames = ofd.FileNames.ToList();
                    string result = await AdbServices.Install(fileNames, device);
                    WriteLog(result, false);
                }
            }
            catch (Exception ex)
            {
                WriteLog(ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }

        internal async Task DownloadFridaGadget(object sender)
        {
            if (tv.SelectedNode == null) return;

            try
            {
                panelLeft.Enabled = false;

                var o = SettingOptions.Read();
                var fridaServerName = o.FridaServerName;
                var deviceSerial = tv.SelectedNode.Name;

                var result = await FridaServerDownloader.DownloadLatestFridaGadget(deviceSerial);
                WriteLog("Frida-Gadget path: " + result, false);

                Process.Start(new ProcessStartInfo()
                {
                    FileName = Path.GetDirectoryName(result),
                    UseShellExecute = true,
                    Verb = "open"
                });
            }
            catch (Exception ex)
            {
                WriteLog(ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }
        }
    }
}