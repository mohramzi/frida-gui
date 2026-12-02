namespace FridaGui.Menus
{
    internal class MenuTop
    {
        Action<string, bool> WriteLog;

        public MenuTop(Action<string, bool> writeLog)
        {
            this.WriteLog = writeLog;
        }

        public async Task CheckFridaVersion(MainUi ui, ToolStripMenuItem fmnuHelpInstallFrida)
        {
            try
            {
                var av = Assembly.GetExecutingAssembly().GetName().Version;
                var ver = $"{av.Major}.{av.Minor}.{av.Build}";
                ui.Text += $" Version {ver}";

                var fridaRelease = await GithubRelease.GetLatestRelease();
                var latestVersion = fridaRelease.TagName;

                var fridaLocalVersion = await FridaService.GetFridaLocalVersion();
                if (fridaLocalVersion == null)
                {
                    fmnuHelpInstallFrida.Text = $"Install Frida Version {latestVersion} on This PC";
                }
                else
                {
                    if (latestVersion != fridaLocalVersion)
                        fmnuHelpInstallFrida.Text = $"Upgrade Frida {latestVersion} on This PC";
                    else
                        fmnuHelpInstallFrida.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                WriteLog(ex.GetAllMessages(), false);
            }
        }

        internal void ClickMenuToolsOptions() => new OptionsUi().ShowDialog();

        internal void SaveScript(object sender, FastColoredTextBox txtScript)
        {
            var menu = sender as ToolStripMenuItem;

            try
            {
                if (string.IsNullOrWhiteSpace(txtScript.Text))
                    return;

                menu.Enabled = false;

                File.WriteAllText(Constants.FRIDA_SCRIPT_FILE, txtScript.Text);
            }
            catch (Exception ex)
            {
                WriteLog(ex.GetAllMessages(), false);
            }
            finally
            {
                menu.Enabled = true;
            }
        }

        internal void NewScript(Components.TabSlide tabRight, TabPage page, FastColoredTextBox txtScript)
        {
            tabRight.SelectedTab = page;
            txtScript.Clear();
        }

        internal void KillFridaProcess(object sender, FridaServiceLine fridaService, LogcatServiceLine logcatService)
        {
            if (fridaService?.IsRunning == false)
            {
                WriteLog("Frida process was not found.", false);
                return;
            }

            var menu = sender as ToolStripMenuItem;
            try
            {
                menu.Enabled = false;
                fridaService.Kill();
                logcatService.Kill();
            }
            catch (Exception ex)
            {
                WriteLog("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                menu.Enabled = true;
            }
        }

        internal async Task InstallFridaOnPC(object sender, Panel panelLeft)
        {
            var menu = sender as ToolStripMenuItem;

            try
            {
                var fridaRelease = await GithubRelease.GetLatestRelease();
                var latestVersion = fridaRelease.TagName;

                var localVersion = await FridaService.GetFridaLocalVersion();
                if (localVersion is not null)
                {
                    if (localVersion == latestVersion)
                    {
                        Alert.Information($"You are using the latest version {localVersion}");
                        return;
                    }

                    if (!Alert.Question($"Current Frida version {localVersion}. Are you sure want to update to {latestVersion}?"))
                        return;
                }
                else
                {
                    if (!Alert.Question($"Are you sure want to install Frida {latestVersion} locally?"))
                        return;
                }

                panelLeft.Enabled = false;
                menu.Enabled = false;

                await FridaService.InstallOrUpdateFridaLocally(s =>
                {
                    if (s.IsError)
                        WriteLog("Error: " + s.Message, false);
                    else
                        WriteLog(s.Message, false);
                });
            }
            catch (Exception ex)
            {
                WriteLog(ex.GetAllMessages(), true);
            }
            finally
            {
                panelLeft.Enabled = true;
                menu.Enabled = true;
            }
        }

    }
}
