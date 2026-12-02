namespace FridaGui.Menus
{
    internal class MenuMain
    {
        Action<string, bool> writeLog;

        public MenuMain(Action<string, bool> writeLog)
        {
            this.writeLog = writeLog;
        }

        internal async Task LoadDevices(object sender, Panel panelLeft, TreeView tv, ContextMenuStrip mnuDevice)
        {
            var menu = sender as ToolStripMenuItem;
            try
            {
                panelLeft.Enabled = false;
                tv.Nodes.Clear();
                var devices = await AdbServices.GetDevices();
                if (devices.Count == 1 && !string.IsNullOrWhiteSpace(devices[0]))
                {
                    var device = devices[0];
                    var deviceNode = new TreeNode
                    {
                        Name = device,
                        Text = device,
                        ImageIndex = 0,
                        SelectedImageIndex = 0,
                        ContextMenuStrip = mnuDevice
                    };

                    tv.Nodes.Add(deviceNode);
                    deviceNode.Expand();
                    return;
                }

                writeLog(devices.Count == 0 ? "No device was found" : "Connect only one Android device to continue.", false);
            }
            catch (Exception ex)
            {
                writeLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                panelLeft.Enabled = true;
            }

        }
    }
}
