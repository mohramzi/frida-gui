namespace FridaGui.Extensions.Commands
{
    public sealed class LogcatServiceLine : IDisposable
    {
        // === Events (dipertahankan & dipakai) ===
        public event Action<string> LineReceived;
        public event Action<string> ErrorReceived;

        // === State ===
        private Process _process;
        private readonly object _processLock = new object();
        private readonly string _adbPath;

        /// <summary>Tambah "-v time" ke logcat.</summary>
        public bool IncludeTimestamps { get; set; } = false;

        public bool IsRunning
        {
            get
            {
                lock (_processLock)
                {
                    try { return _process != null && !_process.HasExited; }
                    catch { return false; }
                }
            }
        }

        public LogcatServiceLine()
        {
            _adbPath = Path.GetFullPath(Constants.ADB_FILE);
        }

        public async Task<int> Run(string package, string serial = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(package))
                throw new ArgumentException("Package name must not be empty.", nameof(package));

            lock (_processLock)
            {
                if (IsRunning)
                    throw new InvalidOperationException("A process is already running. Dispose this instance or create a new one.");
            }

            // Best-effort: cari pid sekali
            string pid = await TryGetPidAsync(package, serial, cancellationToken).ConfigureAwait(false);

            var psi = new ProcessStartInfo
            {
                FileName = _adbPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            if (!string.IsNullOrWhiteSpace(serial))
            {
                psi.ArgumentList.Add("-s");
                psi.ArgumentList.Add(serial);
            }

            psi.ArgumentList.Add("logcat");
            if (IncludeTimestamps)
            {
                psi.ArgumentList.Add("-v");
                psi.ArgumentList.Add("time");
            }

            if (!string.IsNullOrEmpty(pid))
            {
                psi.ArgumentList.Add("--pid");
                psi.ArgumentList.Add(pid);
            }
            else
            {
                // fallback: seluruh log minimal INFO
                psi.ArgumentList.Add("*:I");
            }

            var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };

            // Hook handlers simpel
            proc.OutputDataReceived += (s, e) =>
            {
                if (e.Data != null) LineReceived?.Invoke(e.Data);
            };
            proc.ErrorDataReceived += (s, e) =>
            {
                if (e.Data != null) ErrorReceived?.Invoke(e.Data);
            };

            lock (_processLock) _process = proc;

            try
            {
                if (!proc.Start())
                {
                    ErrorReceived?.Invoke("Failed to start adb logcat process.");
                    return -1;
                }

                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();

                using (cancellationToken.Register(() =>
                {
                    try { Kill(); } catch { }
                }))
                {
#if NET5_0_OR_GREATER
                    await proc.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
#else
                await Task.Run(() => proc.WaitForExit(), cancellationToken).ConfigureAwait(false);
#endif
                    // beri sedikit waktu agar buffer async habis
                    await Task.Delay(100, CancellationToken.None).ConfigureAwait(false);

                    return proc?.ExitCode ?? -1;
                }
            }
            catch (Exception ex)
            {
                ErrorReceived?.Invoke("Exception: " + ex.Message);
                Kill();
                throw;
            }
            finally
            {
                DisposeProcess();
            }
        }

        public async Task<bool> ClearLog(string serial = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = _adbPath,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                if (!string.IsNullOrWhiteSpace(serial))
                {
                    psi.ArgumentList.Add("-s");
                    psi.ArgumentList.Add(serial);
                }
                psi.ArgumentList.Add("logcat");
                psi.ArgumentList.Add("-c");

                using var p = new Process { StartInfo = psi };
                if (!p.Start()) return false;
#if NET5_0_OR_GREATER
                await p.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
#else
            await Task.Run(() => p.WaitForExit(), cancellationToken).ConfigureAwait(false);
#endif
                return p.ExitCode == 0;
            }
            catch (Exception ex)
            {
                ErrorReceived?.Invoke("ClearLog error: " + ex.Message);
                return false;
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
                catch
                {
                    try { _process?.Kill(); } catch { }
                }
            }
        }

        public void Dispose() => DisposeProcess();

        private void DisposeProcess()
        {
            lock (_processLock)
            {
                if (_process == null) return;

                try
                {
                    if (!_process.HasExited)
                    {
                        try { _process.Kill(true); } catch { try { _process.Kill(); } catch { } }
                    }
                }
                catch { }

                try { _process.CancelOutputRead(); } catch { }
                try { _process.CancelErrorRead(); } catch { }

                try { _process.Dispose(); } catch { }
                _process = null;
            }
        }

        // === Util: best-effort dapatkan PID sekali ===
        private async Task<string> TryGetPidAsync(string package, string serial, CancellationToken ct)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = _adbPath,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                if (!string.IsNullOrWhiteSpace(serial))
                {
                    psi.ArgumentList.Add("-s");
                    psi.ArgumentList.Add(serial);
                }
                psi.ArgumentList.Add("shell");
                psi.ArgumentList.Add("pidof");
                psi.ArgumentList.Add("-s");
                psi.ArgumentList.Add(package);

                using var p = new Process { StartInfo = psi };
                if (!p.Start()) return null;

                string stdout = await p.StandardOutput.ReadToEndAsync().ConfigureAwait(false);
#if NET5_0_OR_GREATER
                await p.WaitForExitAsync(ct).ConfigureAwait(false);
#else
            await Task.Run(() => p.WaitForExit(), ct).ConfigureAwait(false);
#endif
                var first = (stdout ?? "")
                    .Trim()
                    .Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault();

                return string.IsNullOrEmpty(first) ? null : first;
            }
            catch (Exception ex)
            {
                // tidak fatal; laporkan lewat ErrorReceived supaya mudah ditelusuri
                ErrorReceived?.Invoke("pidof error: " + ex.Message);
                return null;
            }
        }
    }
}
