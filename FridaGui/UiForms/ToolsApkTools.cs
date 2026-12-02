using System.Threading.Tasks;

namespace FridaGui.UiForms
{
    public partial class ToolsApkTools : Form
    {
        public ToolsApkTools()
        {
            InitializeComponent();
            UiTheme.Apply(this);

            txtPathCompile.AllowDrop = true;
            txtPathDecompile.AllowDrop = true;
            txtPathZipalign.AllowDrop = true;

            txtPathCompile.DragEnter += TxtPathDragEnter;
            txtPathCompile.DragDrop += TxtPathDragDrop;
            txtPathDecompile.DragEnter += TxtPathDragEnter;
            txtPathDecompile.DragDrop += TxtPathDragDrop;
            txtPathZipalign.DragEnter += TxtPathDragEnter;
            txtPathZipalign.DragDrop += TxtPathDragDrop;
        }


        private void TxtPathDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void TxtPathDragDrop(object sender, DragEventArgs e)
        {
            var paths = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (paths?.Length > 0)
            {
                (sender as IconTextBox).Text = string.Join(";", paths);
            }
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                WriteLog("Checking requirements...");
                panelTop.Enabled = false;

                if (File.Exists(Constants.APKTOOL_SETTING_FILE))
                {
                    var setting = SettingApkTool.Read();
                    setting.ToControl(groupKeystore);
                }

                var apktool = new ApkTool();
                var tasks = new List<Task>();

                var apktoolVer = await apktool.CompareVersionApkTool();
                if (apktoolVer.localVersion != apktoolVer.latestVersion)
                {
                    WriteLog("Downloading apk-tool..");
                    tasks.Add(apktool.DownloadLatestApkTool());
                }

                var uberVer = await apktool.CompareVersionUberApkSigner();
                if (uberVer.localVersion != uberVer.latestVersion)
                {
                    WriteLog("Downloading uber-apk-signer..");
                    tasks.Add(apktool.DownloadLatestUberApkSigner());
                }

                if (tasks.Any())
                {
                    await Task.WhenAll(tasks);
                    WriteLog("Downloading completed");
                }
            }
            catch (Exception ex)
            {
                WriteLog("Checking requirement throw exceptions");
                WriteLog(ex.GetAllMessages());
            }
            finally
            {
                panelTop.Enabled = true;
                WriteLog("Checking requirement completed");
            }
        }

        public void WriteLog(string log, bool removeOld = false)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => WriteLog(log, removeOld)));
                return;
            }

            if (removeOld)
                txtLog.Clear();

            if (string.IsNullOrEmpty(txtLog.Text))
                txtLog.Text = log + "\r\n";
            else
            {
                txtLog.AppendText(log + "\r\n");
                txtLog.ScrollToCaret();
            }
        }

        // =========================
        // Decompile
        // =========================
        private async void btnDecompile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPathDecompile.Text))
                return;

            try
            {
                panelTop.Enabled = false;

                var files = txtPathDecompile.Text
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(f => f.Trim())
                    .ToArray();

                bool allApk = files.All(f => string.Equals(Path.GetExtension(f), ".apk", StringComparison.OrdinalIgnoreCase));
                if (!allApk)
                {
                    WriteLog("All files should be .apk files");
                    return;
                }

                bool allExist = files.All(File.Exists);
                if (!allExist)
                {
                    WriteLog("Not all files exist");
                    return;
                }

                WriteLog("Decompiling on progress..", true);
                var apktool = new ApkTool();
                apktool.ErrorReceived += (msg) => WriteLog(msg, false);
                apktool.OutputReceived += (msg) => WriteLog(msg, false);
                apktool.ProcessExited += (code) => WriteLog($"[apktool decompile] exit code: {code}", false);

                foreach (var f in files)
                {
                    WriteLog($"Decompiling: {f}", false);
                    var result = await apktool.Decompile(f).ConfigureAwait(true);
                    if (result.ExitCode != 0)
                    {
                        WriteLog($"Decompile failed for: {f} (exit {result.ExitCode})");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                WriteLog($"[EX] {ex}", true);
            }
            finally
            {
                panelTop.Enabled = true;
            }
        }

        // =========================
        // Compile
        // =========================
        private async void btnCompile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPathCompile.Text))
                return;

            try
            {
                panelTop.Enabled = false;

                var folders = txtPathCompile.Text
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => p.Trim())
                    .ToArray();

                bool allDir = folders.All(Directory.Exists);
                if (!allDir)
                {
                    WriteLog("Not all project directories exist");
                    return;
                }

                WriteLog("Copiling on progress..", true);

                var apktool = new ApkTool();
                apktool.ErrorReceived += (msg) => WriteLog(msg, false);
                apktool.OutputReceived += (msg) => WriteLog(msg, false);
                apktool.ProcessExited += (code) => WriteLog($"[apktool build] exit code: {code}", false);

                var outputs = new List<string>();

                foreach (var dir in folders)
                {
                    string normDir = dir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    string parent = Path.GetDirectoryName(normDir) ?? Environment.CurrentDirectory;
                    string name = Path.GetFileName(normDir);

                    WriteLog($"Building: {dir}", false);

                    var result = await apktool.Compile(dir, forceAll: true).ConfigureAwait(true);
                    if (result.ExitCode != 0)
                    {
                        WriteLog($"Build failed for: {name} (exit {result.ExitCode})");
                        return;
                    }
                    else
                    {
                        outputs.Add(result.OutputPath);
                    }
                }

                if (outputs.Any() && chkAutoSign.Checked)
                {
                    var tool = new ApkTool();
                    tool.ErrorReceived += (msg) => WriteLog(msg, false);
                    tool.OutputReceived += (msg) => WriteLog(msg, false);
                    tool.ProcessExited += (code) => WriteLog($"[zipalign] exit code: {code}", false);

                    foreach (var f in outputs)
                    {
                        bool exit = chkAutoSignUber.Checked
                        ? await tool.SignWithUberAndVerify(f).ConfigureAwait(true)
                        : await tool.SignWithGoogleAndVerify(f).ConfigureAwait(true);

                        if (!exit)
                        {
                            WriteLog($"Zipalign or Sign failed: {Path.GetFileName(f)} (exit {exit})");
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteLog($"[EX] {ex}", true);
            }
            finally
            {
                panelTop.Enabled = true;
            }
        }

        // =========================
        // Zipalign + Sign
        // =========================
        private async void btnZipalign_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPathZipalign.Text))
                return;

            try
            {
                panelTop.Enabled = false;

                var files = txtPathZipalign.Text
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(f => f.Trim())
                    .ToArray();

                bool allApk = files.All(f => string.Equals(Path.GetExtension(f), ".apk", StringComparison.OrdinalIgnoreCase));
                if (!allApk)
                {
                    WriteLog("All files should be .apk files");
                    return;
                }

                bool allExist = files.All(File.Exists);
                if (!allExist)
                {
                    WriteLog("Not all files exist");
                    return;
                }

                var sg = SettingApkTool.Read();
                var keystoreFile = Constants.APKTOOL_KEYSTORE_FILE;

                if (!File.Exists(keystoreFile))
                {
                    WriteLog($"Keystore file not found: {keystoreFile}");
                    return;
                }

                WriteLog("Signing on progress..", true);

                var tool = new ApkTool();
                tool.ErrorReceived += (msg) => WriteLog(msg, false);
                tool.OutputReceived += (msg) => WriteLog(msg, false);
                tool.ProcessExited += (code) => WriteLog($"[zipalign] exit code: {code}", false);

                foreach (var f in files)
                {
                    string outApk = Path.Combine(
                        Path.GetDirectoryName(f) ?? Environment.CurrentDirectory,
                        Path.GetFileNameWithoutExtension(f) + "_signed.apk"
                    );

                    WriteLog($"Zipalign & Sign: {f} -> {outApk}", false);

                    bool exit = chkSignUber.Checked
                        ? await tool.SignWithUberAndVerify(f).ConfigureAwait(true)
                        : await tool.SignWithGoogleAndVerify(f).ConfigureAwait(true);

                    if (!exit)
                    {
                        WriteLog($"Zipalign or Sign failed: {Path.GetFileName(f)} (exit {exit})");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                WriteLog($"[EX] {ex}", true);
            }
            finally
            {
                panelTop.Enabled = true;
            }
        }

        private void txtPath_IconClick(object sender, EventArgs e)
        {
            IconTextBox textbox = sender as IconTextBox;

            try
            {
                textbox.Enabled = false;

                string initialDir = null;
                if (!string.IsNullOrWhiteSpace(textbox.Text))
                {
                    var first = textbox.Text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(first))
                    {
                        if (File.Exists(first)) initialDir = Path.GetDirectoryName(first);
                        else if (Directory.Exists(first)) initialDir = first;
                    }
                }

                if (textbox.Name == nameof(txtPathCompile))
                {
                    using (var fbd = new FolderBrowserDialog()
                    {
                        Description = "Choose project folder",
                        ShowNewFolderButton = true,
                        RootFolder = Environment.SpecialFolder.Desktop
                    })
                    {
                        if (!string.IsNullOrEmpty(initialDir) && Directory.Exists(initialDir))
                            fbd.SelectedPath = initialDir;

                        if (fbd.ShowDialog(this) == DialogResult.OK)
                        {
                            textbox.Text = fbd.SelectedPath;
                        }
                    }
                    return;
                }

                using (var ofd = new OpenFileDialog()
                {
                    Title = "Choose File",
                    Filter = "APK File|*.apk",
                    Multiselect = true,
                    CheckFileExists = true,
                    DereferenceLinks = true
                })
                {
                    if (!string.IsNullOrEmpty(initialDir) && Directory.Exists(initialDir))
                        ofd.InitialDirectory = initialDir;

                    if (ofd.ShowDialog(this) == DialogResult.OK)
                    {
                        textbox.Text = string.Join(";", ofd.FileNames);
                    }
                }
            }
            catch (Exception ex)
            {
                WriteLog(ex.GetAllMessages());
            }
            finally
            {
                textbox.Enabled = true;
            }
        }

        private void txtKeyStorePassword_IconClick(object sender, EventArgs e)
            => txtKeyStorePassword.UseSystemPasswordChar = !txtKeyStorePassword.UseSystemPasswordChar;

        private async void btnKeyStoreOk_Click(object sender, EventArgs e)
        {
            try
            {
                btnKeyStoreOk.Enabled = false;
                var sg = groupKeystore.ToEntity<SettingApkTool>();
                SettingApkTool.Write(sg);

                var keyStorePath = Constants.APKTOOL_KEYSTORE_FILE;

                if (File.Exists(keyStorePath))
                {
                    if (!Alert.Question("File exists. Do you want to overwrite?"))
                        return;

                    File.Delete(keyStorePath);
                }

                var apktool = new ApkTool();
                StringBuilder log = new StringBuilder();

                apktool.ErrorReceived += (message) => { log.AppendLine(message); };
                apktool.OutputReceived += (message) => { log.AppendLine(message); };

                await apktool.GenerateKeystore(
                    keyStorePath,
                    sg.KeyStorePassword,
                    dnameOrgUnit: sg.KeyStoreOrgUnit,
                    dnameOrg: sg.KeyStoreOrg,
                    dnameLocality: sg.KeyStoreLocal,
                    dnameState: sg.KeyStoreState,
                    dnameCountryCode: sg.KeyStoreCountryCode
                ).ConfigureAwait(true);

                WriteLog(log.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(ex.GetAllMessages());
            }
            finally
            {
                btnKeyStoreOk.Enabled = true;
            }
        }

        private void chkAutoSign_CheckedChanged(object sender, EventArgs e)
        {
            chkAutoSignUber.Enabled = chkAutoSign.Checked;
        }
    }
}
