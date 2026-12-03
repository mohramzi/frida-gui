namespace FridaGui.UiForms
{
    public partial class HelpUpdatePip : Form
    {
        private readonly Action<string, bool> writeLog;
        private List<string> pipExecutables = new();

        public HelpUpdatePip(Action<string, bool> writeLog)
        {
            InitializeComponent();
            UiTheme.Apply(this);
            this.writeLog = writeLog;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await RefreshPipVersion();
        }

        private async Task RefreshPipVersion()
        {
            btnUpdate.Enabled = false;
            lblInstalled.Text = "Checking...";
            lblStatus.Text = "Finding pip installations on PATH.";

            try
            {
                pipExecutables = await FindPipExecutables();
                if (pipExecutables.Count == 0)
                {
                    lblInstalled.Text = "Not installed";
                    lblStatus.Text = "No pip.exe found on PATH. Click Install / Update to bootstrap pip for Python.";
                    btnUpdate.Enabled = true;
                    return;
                }

                var versions = new List<string>();
                foreach (var pipExecutable in pipExecutables)
                {
                    var result = await RunProcess(pipExecutable, logOutput: false, "--version");
                    versions.Add(result.ExitCode == 0
                        ? $"{pipExecutable}: {result.Output.Trim()}"
                        : $"{pipExecutable}: unavailable (exit code {result.ExitCode})");
                }

                lblInstalled.Text = string.Join(Environment.NewLine, versions);
                lblStatus.Text = $"Found {pipExecutables.Count} pip installation(s). Update will target all of them.";
                btnUpdate.Enabled = true;
            }
            catch (Exception ex)
            {
                lblInstalled.Text = "Unavailable";
                lblStatus.Text = ex.Message;
                writeLog?.Invoke("Error: " + ex.GetAllMessages(), false);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;

            btnUpdate.Enabled = false;
            lblStatus.Text = "Updating pip installations...";
            using var spinner = new LoadingSpinner(this, "Installing / updating PIP...");
            Exception operationError = null;
            var failedPips = new List<string>();
            var updatedCount = 0;

            try
            {
                spinner.Show(this);
                if (pipExecutables.Count == 0)
                {
                    lblStatus.Text = "Installing pip...";
                    var installResult = await RunProcess("python", logOutput: true, "-m", "ensurepip", "--upgrade");
                    if (installResult.ExitCode != 0)
                        throw new InvalidOperationException($"PIP installation failed with exit code {installResult.ExitCode}. Check the log for details.");

                    pipExecutables = await FindPipExecutables();
                }

                if (pipExecutables.Count == 0)
                    throw new InvalidOperationException("PIP could not be found after installation. Check the log and Python PATH configuration.");

                foreach (var pipExecutable in pipExecutables)
                {
                    lblStatus.Text = $"Updating {pipExecutable}...";
                    var result = await RunProcess(pipExecutable, logOutput: true, "install", "--upgrade", "pip");
                    if (result.ExitCode != 0)
                        failedPips.Add($"{pipExecutable} (exit code {result.ExitCode})");
                    else
                        updatedCount++;
                }

                if (failedPips.Count > 0)
                    operationError = new InvalidOperationException("Some PIP installations could not be updated:\r\n" + string.Join("\r\n", failedPips) + "\r\nCheck the log for details.");
            }
            catch (Exception ex)
            {
                operationError = ex;
                writeLog?.Invoke("Error: " + ex.GetAllMessages(), false);
            }
            finally
            {
                await RefreshPipVersion();
                spinner.CloseLoading();
            }

            if (operationError is not null)
                Alert.Error(operationError);
            else
                Alert.Information($"Updated pip in {updatedCount} installation(s). Check the log for details.");
        }

        private async Task<List<string>> FindPipExecutables()
        {
            var result = await RunProcess("where.exe", logOutput: false, "pip");
            if (result.ExitCode != 0)
                return new List<string>();

            return result.Output
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(path => path.Trim())
                .Where(path => File.Exists(path))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private async Task<(int ExitCode, string Output, string Error)> RunProcess(string fileName, bool logOutput, params string[] arguments)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            foreach (var argument in arguments)
                startInfo.ArgumentList.Add(argument);

            using var process = new Process { StartInfo = startInfo };
            var output = new StringBuilder();
            var error = new StringBuilder();
            var outputLock = new object();

            process.OutputDataReceived += (_, args) =>
            {
                if (args.Data is null)
                    return;

                lock (outputLock)
                    output.AppendLine(args.Data);
                if (logOutput)
                    writeLog?.Invoke(args.Data, false);
            };
            process.ErrorDataReceived += (_, args) =>
            {
                if (args.Data is null)
                    return;

                lock (outputLock)
                    error.AppendLine(args.Data);
                writeLog?.Invoke("Error: " + args.Data, false);
            };

            if (!process.Start())
                throw new InvalidOperationException($"Failed to start process: {fileName}");

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            await process.WaitForExitAsync();
            process.WaitForExit();

            lock (outputLock)
                return (process.ExitCode, output.ToString(), error.ToString());
        }
    }
}
