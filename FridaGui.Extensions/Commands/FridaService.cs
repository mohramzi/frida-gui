namespace FridaGui.Extensions.Commands
{
    public static class FridaService
    {
        public static async Task<string> Run(string command, string serial = null)
        {
            if (string.IsNullOrWhiteSpace(command))
                throw new ArgumentException("command must not be empty", nameof(command));

            var tokens = CommandHelper.TokenizeCommandLine(command);
            if (tokens.Count == 0)
                throw new ArgumentException("command contains no tokens", nameof(command));

            string file = tokens[0];
            string args = tokens.Count > 1
                ? string.Join(" ", tokens.Skip(1).Select(CommandHelper.EscapeArgIfNeeded))
                : string.Empty;

            if (!string.IsNullOrWhiteSpace(serial))
                args = $" -D \"{serial}\" {args}";

            var psi = new ProcessStartInfo
            {
                FileName = file,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = psi };
            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errTask = process.StandardError.ReadToEndAsync();

            await Task.WhenAll(outputTask, errTask);
            await process.WaitForExitAsync();

            var outText = outputTask.Result?.Trim();
            var errText = errTask.Result?.Trim();

            return string.IsNullOrWhiteSpace(outText) ? errText : outText;
        }

        private static long? ParsePidFromPsLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            var m = Regex.Match(line, @"^\s*\S+\s+(\d+)\b");
            if (!m.Success) return null;
            if (long.TryParse(m.Groups[1].Value, out var pid)) return pid;
            return null;
        }

        public static async Task<long?> GetFridaServerPid(string name, string deviceSerial = null)
        {
            var outA = await AdbServices.RunAdb(deviceSerial, $"shell su -c \"ps -A | grep {name}\"");

            if (string.IsNullOrWhiteSpace(outA) || outA.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                outA = await AdbServices.RunAdb(null, $"shell su -c \"ps | grep {name}\"");
            }

            var lines = outA.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                if (line.Contains(name))
                {
                    var pid = ParsePidFromPsLine(line);
                    if (pid.HasValue) return pid;
                }
            }

            return null;
        }

        public static async Task<long?> StartFridaServer(string name, string deviceSerial = null)
        {
            var existing = await GetFridaServerPid(name, deviceSerial);
            if (existing.HasValue) return existing.Value;

            string remotePath = $"/data/local/tmp/{name}";
            string inner = $"{remotePath} >/data/local/tmp/{name}.log 2>&1 & echo $!";
            string shellArgument = $"\"sh -c '{inner}'\"";

            var outText = await AdbServices.RunAdb(deviceSerial, $"shell su -c {shellArgument}");
            var firstLine = (outText ?? string.Empty)
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault()?.Trim();

            if (!string.IsNullOrEmpty(firstLine) && long.TryParse(firstLine, out var pidFromEcho))
            {
                var verified = await GetFridaServerPid(name, deviceSerial);
                return verified ?? pidFromEcho;
            }

            return await GetFridaServerPid(name, deviceSerial);
        }

        public static async Task<long?> StartFridaServer(string name, int port, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));
            if (port <= 0 || port > 65535) throw new ArgumentOutOfRangeException(nameof(port));

            var existing = await GetFridaServerPid(name, deviceSerial);
            if (existing.HasValue)
                await StopFridaServer(name, deviceSerial);

            string remotePath = $"/data/local/tmp/{name}";
            string inner = $"{remotePath} -l 0.0.0.0:{port} >/data/local/tmp/{name}.log 2>&1 & echo $!";
            string shellArgument = $"\"sh -c '{inner}'\"";
            string cmd = $"shell su -c {shellArgument}";

            var outText = await CommandPrompt.Run(cmd);
            var firstLine = (outText ?? string.Empty)
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault()?.Trim();

            await AdbServices.RunAdb(deviceSerial, $"forward tcp:{port} tcp:{port}");
            long? finalPid = null;
            if (!string.IsNullOrEmpty(firstLine) && long.TryParse(firstLine, out var pidFromEcho))
            {
                finalPid = await GetFridaServerPid(name, deviceSerial) ?? pidFromEcho;
            }
            else
            {
                finalPid = await GetFridaServerPid(name, deviceSerial);
            }

            const int retryDelayMs = 500;
            const int maxRetries = 10;
            if (!finalPid.HasValue)
            {
                for (int i = 0; i < maxRetries; i++)
                {
                    await Task.Delay(retryDelayMs);
                    finalPid = await GetFridaServerPid(name, deviceSerial);
                    if (finalPid.HasValue) break;
                }
            }

            return finalPid;
        }

        public static async Task<(bool success, string message)> StopFridaServer(string name, string deviceSerial = null)
        {
            var pid = await GetFridaServerPid(name, deviceSerial);
            if (!pid.HasValue) return (true, null);

            async Task<(string stat, int? ppid)> GetStatAndPpid(long p)
            {
                string cmd = $"shell su -c \"ps -o stat,ppid -p {p} 2>/dev/null | sed -n '2p'\"";
                string outStr = (await AdbServices.RunAdb(deviceSerial, cmd)) ?? string.Empty;
                outStr = outStr.Trim();
                if (string.IsNullOrEmpty(outStr)) return (null, null);

                var parts = outStr.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                {
                    string stat = parts[0];
                    if (int.TryParse(parts[1], out int ppidVal))
                        return (stat, ppidVal);
                    return (stat, null);
                }
                return (null, null);
            }

            async Task<bool> IsPidAlive(long p)
            {
                var newPid = await GetFridaServerPid(name, deviceSerial);
                return newPid.HasValue;
            }

            var (stat, ppid) = await GetStatAndPpid(pid.Value);

            // If not zombie → kill -9
            if (string.IsNullOrEmpty(stat) || !stat.Contains("Z"))
            {
                await AdbServices.RunAdb(deviceSerial, $"shell su -c \"kill -9 {pid.Value}\"");

                for (int i = 0; i < 10; i++)
                {
                    if (!await IsPidAlive(pid.Value)) return (true, null);
                    await Task.Delay(300);
                }

                return (false, $"Frida server (pid {pid.Value}) is still running after kill -9");
            }

            // Zombie case
            if (!ppid.HasValue)
                return (false, "Cannot determine parent PID for zombie process.");

            if (ppid.Value == 1)
                return (false, "Parent is PID 1 (init); cannot kill parent. Reboot may be required.");

            // Ask parent to reap
            await AdbServices.RunAdb(deviceSerial, $"shell su -c \"kill -SIGCHLD {ppid.Value} 2>/dev/null || true\"");

            for (int i = 0; i < 10; i++)
            {
                if (!await IsPidAlive(pid.Value)) return (true, null);
                await Task.Delay(300);
            }

            // Try TERM
            await AdbServices.RunAdb(deviceSerial, $"shell su -c \"kill -TERM {ppid.Value} 2>/dev/null || true\"");

            for (int i = 0; i < 20; i++)
            {
                if (!await IsPidAlive(pid.Value)) return (true, null);
                await Task.Delay(300);
            }

            await AdbServices.RunAdb(deviceSerial, $"shell su -c \"kill -9 {ppid.Value} 2>/dev/null || true\"");

            for (int i = 0; i < 20; i++)
            {
                if (!await IsPidAlive(pid.Value)) return (true, null);
                await Task.Delay(300);
            }

            return (false, "Failed to stop Frida server after SIGCHLD, TERM, and KILL attempts.");
        }

        public static async Task<string> GetFridaLocalVersion()
        {
            try
            {
                var frida_version = await Run("frida --version");
                if (!string.IsNullOrWhiteSpace(frida_version))
                {
                    var ver = frida_version.ElementAtOrDefault(0).ToString();
                    if (int.TryParse(ver, out int v))
                    {
                        return frida_version;
                    }
                }

                return null;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public static async Task<string> GetFridaServerVersion(string name, string deviceSerial = null)
        {
            var outText = await AdbServices.RunAdb(deviceSerial, $"shell su -c \"/data/local/tmp/{name} --version\"");
            return outText.Contains("inaccessible or not found") ? null : outText;
        }

        public static async Task<string> InstallOrUpdateFridaLocally(Action<ProcessMessage> subscribe)
        {
            var version = await GetFridaLocalVersion();
            var command = version is not null ? "pip install --upgrade frida-tools frida" : "pip install frida-tools";
            //python -m pip install --force-reinstall --no-user frida-tools

            /*
            "C:\Program Files\Python314\python.exe" -m pip install --upgrade pip
            "C:\Program Files\Python314\python.exe" -m pip install --force-reinstall --no-user frida-tools
             */
            return await CommandPrompt.Run(command, subscribe);
        }

        public static async Task<bool> CheckIfFridaServerExist(string name, string deviceSerial = null)
        {
            var outText = await AdbServices.RunAdb(deviceSerial, $"shell su -c \"ls -l /data/local/tmp/{name}\"");
            return !outText.Contains("No such file or directory");
        }

        public static async Task<string> InstallOrUpdateFridaServer(string fridaServerName, string deviceSerial, Action<ProcessMessage> subscribe)
        {
            await StopFridaServer(fridaServerName, deviceSerial);

            var strBuilder = new StringBuilder();
            var fridaSrvFileName = await FridaServerDownloader.DownloadLatestFridaServer(deviceSerial);
            var unzippedFilePath = Unzipper.UnzipToFile(fridaSrvFileName, fridaServerName);
            var unzippedFileName = Path.GetFileName(unzippedFilePath);


            string checkAndRemoveCmd = $"shell \"su -c 'if [ -f /data/local/tmp/{unzippedFileName} ]; then rm -f /data/local/tmp/{unzippedFileName} && echo Current file {unzippedFileName} removed; else echo No frida file need to remove; fi'\"";
            var precheckLog = await AdbServices.RunAdb(deviceSerial, checkAndRemoveCmd);
            strBuilder.Append(precheckLog);

            var log1 = await AdbServices.RunAdb(deviceSerial, $"push \"{unzippedFilePath}\" /data/local/tmp");
            strBuilder.AppendLine(log1);

            var log2 = await AdbServices.RunAdb(deviceSerial, $"shell \"su -c 'chmod 755 /data/local/tmp/{unzippedFileName} && echo EXIT:$? && ls -l /data/local/tmp/{unzippedFileName}'\"", subscribe);
            strBuilder.AppendLine((log2 ?? string.Empty).Replace("EXIT:0", "Success"));

            subscribe?.Invoke(new ProcessMessage("Deleting files", false));

            if (File.Exists(fridaSrvFileName)) File.Delete(fridaSrvFileName);
            if (File.Exists(unzippedFilePath)) File.Delete(unzippedFilePath);
            if (File.Exists(unzippedFileName)) File.Delete(unzippedFileName);

            return strBuilder.ToString();
        }

        public static async Task<int?> GetFridaServerPort(string name, string deviceSerial = null)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));

            var pid = await GetFridaServerPid(name, deviceSerial);
            if (pid.HasValue)
            {
                var cmdlineOut = await AdbServices.RunAdb(deviceSerial, $"shell su -c \"tr '\\0' ' ' < /proc/{pid.Value}/cmdline\"");
                if (!string.IsNullOrWhiteSpace(cmdlineOut))
                {
                    // result pattern :<port> (mis. 0.0.0.0:27043 or :27043)
                    var m = Regex.Match(cmdlineOut, @":(?<port>\d{4,5})");
                    if (m.Success && int.TryParse(m.Groups["port"].Value, out var portFromCmdline))
                    {
                        return portFromCmdline;
                    }

                    var m2 = Regex.Match(cmdlineOut, @"-l\s+[^:]*:(?<port>\d{4,5})");
                    if (m2.Success && int.TryParse(m2.Groups["port"].Value, out var portFromL))
                    {
                        return portFromL;
                    }
                }
            }

            var commonPorts = Enumerable.Range(27040, 11); // 27040..27050
            foreach (var p in commonPorts)
            {
                var netstatOut = await AdbServices.RunAdb(deviceSerial, $"shell su -c \"netstat -tuln 2>/dev/null | grep ':{p}\\b' || true\"");
                if (!string.IsNullOrWhiteSpace(netstatOut))
                {
                    return p;
                }
            }

            return null;
        }
    }

    public sealed class FridaServiceLine : IDisposable
    {
        public event Action<string> LineReceived;

        private Process _process;
        private readonly object _processLock = new object();

        public bool IsRunning
        {
            get
            {
                lock (_processLock)
                {
                    try
                    {
                        return _process != null && !_process.HasExited;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
        }

        public async Task<int> Run(string command, string serial = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command))
                throw new ArgumentException("Command must not be empty.", nameof(command));

            lock (_processLock)
            {
                if (IsRunning)
                    throw new InvalidOperationException("A process is already running. Dispose of the current instance or create a new one.");
            }

            var tokens = CommandHelper.TokenizeCommandLine(command);
            if (tokens.Count == 0)
                throw new ArgumentException("Command contains no tokens.", nameof(command));

            if (!string.IsNullOrWhiteSpace(serial))
            {
                tokens.Add("-D");
                tokens.Add(serial);
            }

            var psi = new ProcessStartInfo
            {
                FileName = tokens[0],
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            foreach (var t in tokens.Skip(1))
                psi.ArgumentList.Add(t);

            var newProcess = new Process { StartInfo = psi, EnableRaisingEvents = true };

            newProcess.OutputDataReceived += OnProcessDataReceived;
            newProcess.ErrorDataReceived += OnProcessErrorReceived;

            lock (_processLock)
            {
                _process = newProcess;
            }

            try
            {
                if (!_process.Start())
                {
                    LineReceived?.Invoke("Failed to start the process.");
                    return -1;
                }

                _process.BeginOutputReadLine();
                _process.BeginErrorReadLine();

                using (cancellationToken.Register(() => Kill()))
                {
                    await _process.WaitForExitAsync().ConfigureAwait(false);

                    await Task.Delay(100, CancellationToken.None);

                    int exitCode = _process?.ExitCode ?? -1;
                    LineReceived?.Invoke("EXIT:" + exitCode);
                    return exitCode;
                }
            }
            catch (Exception ex)
            {
                LineReceived?.Invoke($"An exception occurred while managing the process: {ex.GetAllMessages()}");
                Kill();
                throw;
            }
            finally
            {
                DisposeProcess();
            }
        }

        public void Kill()
        {
            lock (_processLock)
            {
                if (!IsRunning) return;

                try
                {
                    _process?.Kill(entireProcessTree: true);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to kill frida process: {ex.GetAllMessages()}");
                }
            }
        }

        private void OnProcessDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (e.Data != null)
                LineReceived?.Invoke(e.Data);
        }

        private void OnProcessErrorReceived(object sender, DataReceivedEventArgs e)
        {
            if (e.Data != null)
                LineReceived?.Invoke("" + e.Data);
        }

        public void Dispose() => Kill();

        private void DisposeProcess()
        {
            lock (_processLock)
            {
                if (_process == null) return;

                _process.OutputDataReceived -= OnProcessDataReceived;
                _process.ErrorDataReceived -= OnProcessErrorReceived;
                _process.Dispose();
                _process = null;
            }
        }
    }


}
