namespace FridaGui.Extensions.Commands
{
    public class ApkTool
    {
        string defaultAlias => "release";

        public event Action<string> OutputReceived;
        public event Action<string> ErrorReceived;
        public event Action<int> ProcessExited;
        public event Action<string, string> ProcessStarted;

        private string javaPath;
        private List<string> javaPaths = [];

        const string apkToolPath = Constants.APKTOOL_FOLDER;
        string keystorePath = Constants.APKTOOL_KEYSTORE_FILE;
        string password = null;

        const string BUILD_PATH = Constants.BUILD_FOLDER;
        const string API_APKTOOL = "https://api.github.com/repos/iBotPeaches/Apktool/releases/latest";
        const string API_UBER_APK_SIGNER = "https://api.github.com/repos/patrickfav/uber-apk-signer/releases/latest";

        public ApkTool()
        {
            var sg = SettingApkTool.Read();
            password = sg.KeyStorePassword;
            GetJavaPath();
        }

        public async Task<int> GenerateKeystore(string keystorePath, string storePassword, int validityDays = 365 * 30, string dnameCommonName = "Android Release", string dnameOrgUnit = "Mobile", string dnameOrg = "Company", string dnameLocality = "Jakarta", string dnameState = "DKI", string dnameCountryCode = "ID", CancellationToken ct = default)
        {
            var keytool = GetJavaSiblingTool("keytool");
            var dname = $"CN={dnameCommonName}, OU={dnameOrgUnit}, O={dnameOrg}, L={dnameLocality}, S={dnameState}, C={dnameCountryCode}";
            var dir = Path.GetDirectoryName(Path.GetFullPath(keystorePath));
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            var args =
                $"-genkeypair -v " +
                $"-keystore {Quote(keystorePath)} " +
                $"-storepass {EscapeForShell(storePassword)} " +
                $"-alias {Quote(defaultAlias)} " +
                $"-keyalg RSA -keysize 2048 -sigalg SHA256withRSA " +
                $"-keypass {EscapeForShell(storePassword)} " +
                $"-validity {validityDays} " +
                $"-dname {Quote(dname)}";

            return await RunProcessAsync(keytool, args, ct);
        }

        public async Task<(int ExitCode, string OutputPath)> Decompile(string inputApkPath, CancellationToken ct = default)
        {
            if (!File.Exists(inputApkPath))
                throw new FileNotFoundException($"File not found: {inputApkPath}");

            string outputDir = Path.GetDirectoryName(inputApkPath);
            var apktoolJar = GetLatestJar(apkToolPath, "apktool", true);
            //var args = $"-jar {Quote(apktoolJar)} d -f -o {Quote(outputDir)} {Quote(inputApkPath)}";
            //var code = await RunProcessAsync(javaPath, args, ct);
            //return (code, outputDir);

            var args = $"-jar {Quote(apktoolJar)} d -f {Quote(inputApkPath)}";
            var code = await RunProcessAsync(javaPath, args, ct, Path.GetDirectoryName(inputApkPath));
            return (code, Path.Combine(Path.GetDirectoryName(inputApkPath)!, Path.GetFileNameWithoutExtension(inputApkPath)));

        }

        public async Task<(int ExitCode, string OutputPath)> Compile(string projectFolder, bool forceAll = false, CancellationToken ct = default)
        {
            var outApkPath = Path.Combine(Path.GetDirectoryName(projectFolder), Path.GetFileName(projectFolder) + ".apk");
            var apktoolJar = GetLatestJar(apkToolPath, "apktool", true);
            var outDir = Path.GetDirectoryName(Path.GetFullPath(outApkPath));

            var sb = new System.Text.StringBuilder();
            sb.Append($"-jar {Quote(apktoolJar)} b ");
            if (forceAll) sb.Append("-f ");
            sb.Append($"-o {Quote(outApkPath)} {Quote(projectFolder)}");

            var code = await RunProcessAsync(javaPath, sb.ToString(), ct);
            return (code, outApkPath);
        }

        public async Task<bool> SignWithGoogleAndVerify(string apkPath, CancellationToken ct = default)
        {
            // --- Normalisasi path & target nama file ---
            apkPath = Path.GetFullPath(apkPath);
            keystorePath = Path.GetFullPath(keystorePath);

            var isWin = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows);
            var dir = Path.GetDirectoryName(apkPath) ?? Environment.CurrentDirectory;
            var baseName = Path.GetFileNameWithoutExtension(apkPath);

            var alignedApk = Path.Combine(dir, baseName + "-aligned.apk");
            var expectedAlignedSigned = Path.Combine(dir, baseName + "-aligned-signed.apk");

            Directory.CreateDirectory(dir);

            // --- Bersihkan artefak sebelumnya ---
            SafeDelete(alignedApk);
            SafeDelete(expectedAlignedSigned);
            SafeDelete(expectedAlignedSigned + ".idsig");

            // --- Resolve tools (zipalign & apksigner) ---
            var zipalignPath = ResolveTool("zipalign", BUILD_PATH);
            var apksignerPath = ResolveTool("apksigner", BUILD_PATH); // akan ketemu .bat/.cmd/.exe di BUILD_FOLDER atau PATH

            // --- ZIPALIGN (invoke event) ---
            var zaPsi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = zipalignPath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                WorkingDirectory = dir
            };
            zaPsi.ArgumentList.Add("-f");
            zaPsi.ArgumentList.Add("-p");
            zaPsi.ArgumentList.Add("4");
            zaPsi.ArgumentList.Add(apkPath);
            zaPsi.ArgumentList.Add(alignedApk);

            var zExit = await RunAndLogAsync(zaPsi, ct).ConfigureAwait(false);
            if (zExit.code != 0)
                throw new Exception($"zipalign failed (exit {zExit.code}). Output:\n{zExit.output}");

            // --- SIGN (quoting aman Windows vs non-Windows) ---
            var signPsi = new System.Diagnostics.ProcessStartInfo
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                WorkingDirectory = dir
            };

            if (isWin)
            {
                signPsi.FileName = "cmd.exe";
                signPsi.ArgumentList.Add("/C");
                // Rangkai satu command string setelah /C
                string cmd = string.Join(" ", new[]
                {
                    CmdQ(apksignerPath), "sign",
                    "--ks",              CmdQ(keystorePath),
                    "--ks-key-alias",    defaultAlias,
                    "--ks-pass",         $"pass:{password}",
                    "--key-pass",        $"pass:{password}",
                    "--v1-signing-enabled", "true",
                    "--v2-signing-enabled", "true",
                    "--v3-signing-enabled", "true",
                    "--out",             CmdQ(expectedAlignedSigned),
                    CmdQ(alignedApk)
                });
                signPsi.ArgumentList.Add(cmd);
            }
            else
            {
                signPsi.FileName = apksignerPath;
                signPsi.ArgumentList.Add("sign");
                signPsi.ArgumentList.Add("--ks"); signPsi.ArgumentList.Add(keystorePath);
                signPsi.ArgumentList.Add("--ks-key-alias"); signPsi.ArgumentList.Add(defaultAlias);
                signPsi.ArgumentList.Add("--ks-pass"); signPsi.ArgumentList.Add($"pass:{password}");
                signPsi.ArgumentList.Add("--key-pass"); signPsi.ArgumentList.Add($"pass:{password}");
                signPsi.ArgumentList.Add("--v1-signing-enabled"); signPsi.ArgumentList.Add("true");
                signPsi.ArgumentList.Add("--v2-signing-enabled"); signPsi.ArgumentList.Add("true");
                signPsi.ArgumentList.Add("--v3-signing-enabled"); signPsi.ArgumentList.Add("true");
                signPsi.ArgumentList.Add("--out"); signPsi.ArgumentList.Add(expectedAlignedSigned);
                signPsi.ArgumentList.Add(alignedApk);
            }

            var sExit = await RunAndLogAsync(signPsi, ct).ConfigureAwait(false);
            if (sExit.code != 0)
                throw new Exception($"apksigner sign failed (exit {sExit.code}). Output:\n{sExit.output}");

            // --- VERIFY ---
            var verifyPsi = new System.Diagnostics.ProcessStartInfo
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                WorkingDirectory = dir
            };

            if (isWin)
            {
                verifyPsi.FileName = "cmd.exe";
                verifyPsi.ArgumentList.Add("/C");
                string cmd = string.Join(" ", new[]
                {
            CmdQ(apksignerPath), "verify",
            "--verbose", "--print-certs",
            CmdQ(expectedAlignedSigned)
        });
                verifyPsi.ArgumentList.Add(cmd);
            }
            else
            {
                verifyPsi.FileName = apksignerPath;
                verifyPsi.ArgumentList.Add("verify");
                verifyPsi.ArgumentList.Add("--verbose");
                verifyPsi.ArgumentList.Add("--print-certs");
                verifyPsi.ArgumentList.Add(expectedAlignedSigned);
            }

            var vExit = await RunAndLogAsync(verifyPsi, ct).ConfigureAwait(false);
            if (vExit.code != 0)
                throw new Exception($"apksigner verify failed (exit {vExit.code}). Output:\n{vExit.output}");

            // --- Cleanup: sisakan base.apk & base-aligned-signed.apk ---
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                Path.GetFullPath(apkPath),
                Path.GetFullPath(expectedAlignedSigned)
            };

            foreach (var path in Directory.EnumerateFiles(dir, baseName + "*", SearchOption.TopDirectoryOnly))
            {
                var full = Path.GetFullPath(path);
                if (!allowed.Contains(full)) SafeDelete(full); // hapus *-aligned.apk, *.idsig, tmp lain
            }
            SafeDelete(expectedAlignedSigned + ".idsig");

            // --- Notifikasi sukses ---
            OutputReceived?.Invoke($"[google-sign] OK → {expectedAlignedSigned}");
            return true;

            // ===== Helpers lokal =====

            // Quote untuk konteks "cmd.exe /C <command-string>"
            string CmdQ(string s)
            {
                if (string.IsNullOrEmpty(s)) return "\"\"";
                if (s.Length >= 2 && s[0] == '"' && s[^1] == '"') return s; // sudah quoted
                s = s.Replace("\"", "\\\"");
                if (s.IndexOfAny(new[] { ' ', '\t', '&', '|', '(', ')', '^' }) >= 0)
                    return $"\"{s}\"";
                return s;
            }

            void SafeDelete(string p)
            {
                try { if (!string.IsNullOrEmpty(p) && File.Exists(p)) File.Delete(p); } catch { }
            }

            string ResolveTool(string preferred, string buildPath)
            {
                // 1) absolute & exists
                if (!string.IsNullOrWhiteSpace(preferred) && Path.IsPathRooted(preferred) && File.Exists(preferred))
                    return preferred;

                // 2) coba dari BUILD_FOLDER
                var buildDir = Path.GetFullPath(buildPath ?? ".");
                var candidates = isWin
                    ? new[]
                      {
                  Path.Combine(buildDir, preferred),
                  Path.Combine(buildDir, preferred + ".bat"),
                  Path.Combine(buildDir, preferred + ".cmd"),
                  Path.Combine(buildDir, preferred + ".exe"),
                      }
                    : new[]
                      {
                  Path.Combine(buildDir, preferred)
                      };

                foreach (var c in candidates)
                    if (File.Exists(c)) return c;

                // 3) fallback: nama itu sendiri (andalkan PATH)
                return preferred;
            }

            async Task<(int code, string output)> RunAndLogAsync(System.Diagnostics.ProcessStartInfo psi, CancellationToken token)
            {
                var sb = new System.Text.StringBuilder();
                using var p = new System.Diagnostics.Process { StartInfo = psi, EnableRaisingEvents = true };

                // Fire started
                try { ProcessStarted?.Invoke(psi.FileName, string.Join(" ", psi.ArgumentList)); } catch { }

                var tcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

                p.OutputDataReceived += (s, e) => { if (e.Data != null) { sb.AppendLine(e.Data); try { OutputReceived?.Invoke(e.Data); } catch { } } };
                p.ErrorDataReceived += (s, e) => { if (e.Data != null) { sb.AppendLine(e.Data); try { ErrorReceived?.Invoke(e.Data); } catch { } } };
                p.Exited += (s, e) =>
                {
                    var code = p.ExitCode;
                    try { p.Dispose(); } catch { }
                    try { ProcessExited?.Invoke(code); } catch { }
                    tcs.TrySetResult(code);
                };

                if (!p.Start()) return (-1, "failed to start process");
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();

                using (token.Register(() => { try { if (!p.HasExited) p.Kill(true); } catch { } }))
                {
                    var code = await tcs.Task.ConfigureAwait(false);
                    return (code, sb.ToString().TrimEnd());
                }
            }
        }

        public async Task<bool> SignWithUberAndVerify(string apkPath, CancellationToken ct = default)
        {
            apkPath = Path.GetFullPath(apkPath);
            keystorePath = Path.GetFullPath(keystorePath);

            var signedName = Path.GetFileNameWithoutExtension(apkPath);
            var dir = Path.GetDirectoryName(apkPath) ?? Environment.CurrentDirectory;
            var signedPath = Path.Combine(dir, $"{signedName}-aligned-signed.apk");
            if (File.Exists(signedPath)) File.Delete(signedPath);

            string toolsDir = Path.GetFullPath(apkToolPath);
            string uberJar = Directory.EnumerateFiles(toolsDir, "uber-apk-signer*.jar", SearchOption.TopDirectoryOnly)
                                .OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase)
                                .FirstOrDefault()
                                ?? throw new FileNotFoundException("uber-apk-signer jar not found in apk-tools", toolsDir);

            string baseName = Path.GetFileNameWithoutExtension(apkPath);
            string expectedAligned = Path.Combine(dir, baseName + "-aligned.apk");
            string expectedAlignedSigned = Path.Combine(dir, baseName + "-aligned-signed.apk");

            // ====== jalankan uber-apk-signer (invoke event) ======
            var uberPsi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "java",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                WorkingDirectory = dir
            };
            uberPsi.ArgumentList.Add("-jar"); uberPsi.ArgumentList.Add(uberJar);
            uberPsi.ArgumentList.Add("--apks"); uberPsi.ArgumentList.Add(apkPath);
            uberPsi.ArgumentList.Add("--out"); uberPsi.ArgumentList.Add(dir);
            // uberPsi.ArgumentList.Add("--overwrite");  // tetap tidak dipakai
            uberPsi.ArgumentList.Add("--ks"); uberPsi.ArgumentList.Add(keystorePath);
            uberPsi.ArgumentList.Add("--ksAlias"); uberPsi.ArgumentList.Add(defaultAlias);
            uberPsi.ArgumentList.Add("--ksPass"); uberPsi.ArgumentList.Add(password);
            uberPsi.ArgumentList.Add("--ksKeyPass"); uberPsi.ArgumentList.Add(password);

            var uberCode = await RunAndLogAsync(uberPsi, ct).ConfigureAwait(false);
            if (uberCode.code != 0)
                throw new Exception($"uber-apk-signer failed (exit {uberCode.code}). Output:\n{uberCode.output}");

            string produced = null;
            if (File.Exists(expectedAlignedSigned)) produced = expectedAlignedSigned;
            else if (File.Exists(expectedAligned)) produced = expectedAligned;
            else
            {
                produced = Directory.EnumerateFiles(dir, baseName + "*signed*.apk", SearchOption.TopDirectoryOnly)
                            .OrderByDescending(f => File.GetLastWriteTimeUtc(f))
                            .FirstOrDefault()
                            ?? Directory.EnumerateFiles(dir, "*signed*.apk", SearchOption.TopDirectoryOnly)
                                .OrderByDescending(f => File.GetLastWriteTimeUtc(f))
                                .FirstOrDefault();
            }

            if (string.IsNullOrEmpty(produced) || !File.Exists(produced))
                throw new FileNotFoundException(
                    "Signed artifact not found after uber-apk-signer run.",
                    $"Looked for: {expectedAlignedSigned}, {expectedAligned}, and *signed*.apk."
                );

            if (!string.Equals(Path.GetFullPath(produced), Path.GetFullPath(expectedAlignedSigned), StringComparison.OrdinalIgnoreCase))
            {
                SafeDelete(expectedAlignedSigned);
                File.Copy(produced, expectedAlignedSigned, overwrite: true);
            }

            // ====== verify via apksigner (invoke event) ======
            var apksignerPath = ResolveTool("apksigner"); // .bat/.cmd/.exe akan di-handle ResolveTool
            var isWin = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows);

            var verifyPsi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = isWin ? "cmd.exe" : apksignerPath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                WorkingDirectory = dir
            };
            if (isWin)
            {
                verifyPsi.ArgumentList.Add("/C");
                verifyPsi.ArgumentList.Add(apksignerPath);
                verifyPsi.ArgumentList.Add("verify");
                verifyPsi.ArgumentList.Add("--verbose");
                verifyPsi.ArgumentList.Add("--print-certs");
                verifyPsi.ArgumentList.Add(expectedAlignedSigned);
            }
            else
            {
                verifyPsi.ArgumentList.Add("verify");
                verifyPsi.ArgumentList.Add("--verbose");
                verifyPsi.ArgumentList.Add("--print-certs");
                verifyPsi.ArgumentList.Add(expectedAlignedSigned);
            }

            var verifyCode = await RunAndLogAsync(verifyPsi, ct).ConfigureAwait(false);
            if (verifyCode.code != 0)
                throw new Exception($"apksigner verify failed (exit {verifyCode.code}). Output:\n{verifyCode.output}");

            // ====== cleanup ======
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                Path.GetFullPath(apkPath),
                Path.GetFullPath(expectedAlignedSigned)
            };

            foreach (var path in Directory.EnumerateFiles(dir, baseName + "*", SearchOption.TopDirectoryOnly))
            {
                var full = Path.GetFullPath(path);
                if (!allowed.Contains(full)) SafeDelete(full);
            }

            SafeDelete(expectedAlignedSigned + ".idsig");

            OutputReceived?.Invoke($"[uber-sign] OK → {expectedAlignedSigned}");
            return true;

            static void SafeDelete(string path)
            {
                try { if (!string.IsNullOrEmpty(path) && File.Exists(path)) File.Delete(path); } catch { }
            }
        }

        public async Task<(string localVersion, string latestVersion)> CompareVersionApkTool()
        {
            return await CompareVersion("apktool_", API_APKTOOL);
        }

        public async Task<string> DownloadLatestApkTool()
        {
            return await DownloadLatest("apktool_", API_APKTOOL);
        }

        public async Task<(string localVersion, string latestVersion)> CompareVersionUberApkSigner()
        {
            return await CompareVersion("uber-apk-signer-", API_UBER_APK_SIGNER);
        }

        public async Task<string> DownloadLatestUberApkSigner()
        {
            return await DownloadLatest("uber-apk-signer-", API_UBER_APK_SIGNER);

        }

        private async Task<(string localVersion, string latestVersion)> CompareVersion(string filePrefix, string url)
        {
            var latestVersion = await GetLatestVersionFromGithubAsync(url);

            var path = Path.GetFullPath(apkToolPath);
            var files = Directory.EnumerateFiles(path, $"{filePrefix}*.jar", SearchOption.TopDirectoryOnly);

            string bestLocal = null;
            Version bestLocalParsed = null;

            foreach (var f in files)
            {
                var name = Path.GetFileName(f);
                var ver = TryExtractVersionFromFileName(name);
                if (string.IsNullOrWhiteSpace(ver)) continue;

                if (Version.TryParse(NormalizeVersionForParse(ver), out var parsed))
                {
                    if (bestLocalParsed is null || parsed > bestLocalParsed)
                    {
                        bestLocalParsed = parsed;
                        bestLocal = ver;
                    }
                }
                else
                {
                    if (bestLocal is null || string.CompareOrdinal(ver, bestLocal) > 0)
                    {
                        bestLocal = ver;
                    }
                }
            }

            return (bestLocal, latestVersion);
        }

        private async Task<string> DownloadLatest(string filePrefix, string url)
        {
            var release = await GithubRelease.GetLatestRelease(url);
            var version = (release.TagName ?? "unknown").Trim();
            if (version.StartsWith("v", StringComparison.OrdinalIgnoreCase))
                version = version.Substring(1);

            var http = HttpClientFactory.CreateClient();

            var jar = release.Assets? .FirstOrDefault(a => a.Name.EndsWith(".jar", StringComparison.OrdinalIgnoreCase)) ?? throw new InvalidOperationException("Asset .jar apktool tidak ditemukan.");

            var path = Path.GetFullPath(apkToolPath);
            var destPath = Path.Combine(path, $"{filePrefix}{version}.jar");

            using var jarResp = await http.GetAsync(jar.BrowserDownloadUrl, HttpCompletionOption.ResponseHeadersRead);
            jarResp.EnsureSuccessStatusCode();

            await using (var fs = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await jarResp.Content.CopyToAsync(fs, null);
            }

            return destPath;
        }

        private void GetJavaPath()
        {
            if (!string.IsNullOrEmpty(javaPath)) return;

            bool isWin = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = isWin ? "cmd.exe" : "/bin/bash",
                Arguments = isWin ? "/C where java" : "-c \"which java\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var p = System.Diagnostics.Process.Start(psi);

            var stdout = p.StandardOutput.ReadToEnd();
            p.WaitForExit();
            var lines = (stdout ?? "").Replace("\r", "").Split('\n');

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                javaPaths.Add(line);
            }

            if (javaPaths.Count > 0)
            {
                var candidate = javaPaths.ElementAtOrDefault(1) ?? javaPaths.ElementAtOrDefault(0);
                if (!string.IsNullOrEmpty(candidate) && File.Exists(candidate))
                {
                    javaPath = candidate;
                }
            }
        }

        private string ResolveTool(string preferredPathOrName)
        {
            // Jika absolute & ada, langsung pakai
            if (!string.IsNullOrWhiteSpace(preferredPathOrName) &&
                (Path.IsPathRooted(preferredPathOrName) && File.Exists(preferredPathOrName)))
                return preferredPathOrName;

            // Coba dari BUILD_FOLDER dulu
            var buildDir = Path.GetFullPath(BUILD_PATH);
            var isWin = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows);

            string[] candidates =
            {
                preferredPathOrName,
                Path.Combine(buildDir, preferredPathOrName),
                isWin ? Path.Combine(buildDir, preferredPathOrName + ".bat") : Path.Combine(buildDir, preferredPathOrName),
                isWin ? Path.Combine(buildDir, preferredPathOrName + ".cmd") : Path.Combine(buildDir, preferredPathOrName),
                isWin ? Path.Combine(buildDir, preferredPathOrName + ".exe") : Path.Combine(buildDir, preferredPathOrName),
            };

            foreach (var c in candidates)
                if (!string.IsNullOrWhiteSpace(c) && File.Exists(c)) return c;

            // Terakhir: andalkan PATH
            return preferredPathOrName;
        }

        private async Task<(int code, string output)> RunAndLogAsync(System.Diagnostics.ProcessStartInfo psi, CancellationToken token)
        {
            var sb = new System.Text.StringBuilder();
            using var p = new System.Diagnostics.Process { StartInfo = psi, EnableRaisingEvents = true };

            // Fire "started"
            try { ProcessStarted?.Invoke(psi.FileName, string.Join(" ", psi.ArgumentList)); } catch { }

            var tcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

            p.OutputDataReceived += (s, e) =>
            {
                if (e.Data != null)
                {
                    sb.AppendLine(e.Data);
                    try { OutputReceived?.Invoke(e.Data); } catch { }
                }
            };
            p.ErrorDataReceived += (s, e) =>
            {
                if (e.Data != null)
                {
                    sb.AppendLine(e.Data);
                    try { ErrorReceived?.Invoke(e.Data); } catch { }
                }
            };
            p.Exited += (s, e) =>
            {
                var code = p.ExitCode;
                try { p.Dispose(); } catch { }
                try { ProcessExited?.Invoke(code); } catch { }
                tcs.TrySetResult(code);
            };

            if (!p.Start()) return (-1, "failed to start process");

            p.BeginOutputReadLine();
            p.BeginErrorReadLine();

            using (token.Register(() => { try { if (!p.HasExited) p.Kill(true); } catch { } }))
            {
                var code = await tcs.Task.ConfigureAwait(false);
                return (code, sb.ToString().TrimEnd());
            }
        }

        private async Task<int> RunProcessAsync(string fileName, string arguments, CancellationToken ct, string workingDirectory = null)
        {
            var tcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments ?? "",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                WorkingDirectory = workingDirectory ?? Environment.CurrentDirectory,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };
            var outputDone = new TaskCompletionSource();
            var errorDone = new TaskCompletionSource();

            proc.OutputDataReceived += (s, e) =>
            {
                if (e.Data == null) outputDone.TrySetResult();
                else OutputReceived?.Invoke(e.Data);
            };
            proc.ErrorDataReceived += (s, e) =>
            {
                if (e.Data == null) errorDone.TrySetResult();
                else ErrorReceived?.Invoke(e.Data);
            };

            proc.Exited += (s, e) => tcs.TrySetResult(proc.ExitCode);

            ProcessStarted?.Invoke(psi.FileName, psi.Arguments);

            if (!proc.Start())
                throw new InvalidOperationException("Failed to start process");

            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();

            using var reg = ct.Register(() => { try { if (!proc.HasExited) proc.Kill(true); } catch { } });

            var exitCode = await tcs.Task.ConfigureAwait(false);
            await Task.WhenAll(outputDone.Task, errorDone.Task);
            proc.WaitForExit();
            proc.Dispose();

            ProcessExited?.Invoke(exitCode);
            return exitCode;
        }

        private string GetJavaSiblingTool(string toolName)
        {
            foreach (var java in javaPaths)
            {
                if (Path.IsPathRooted(java) && File.Exists(java))
                {
                    var bin = Path.GetDirectoryName(java);
                    if (!string.IsNullOrEmpty(bin))
                    {
                        var candidate = Path.Combine(bin, toolName + (Environment.OSVersion.Platform == PlatformID.Win32NT ? ".exe" : ""));
                        if (File.Exists(candidate))
                        {
                            if (candidate.Contains(" "))
                                return $"\"{candidate}\"";
                            return candidate;
                        }
                    }
                }
            }
            return toolName; // rely on PATH
        }

        private Version ExtractVersionFromString(string s)
        {
            var matches = System.Text.RegularExpressions.Regex.Matches(s ?? "", @"(?<!\d)(\d+(?:[._]\d+){0,3})(?!\d)");
            if (matches.Count == 0) return null;

            string best = null;
            int bestParts = -1, bestLen = -1;
            foreach (System.Text.RegularExpressions.Match m in matches)
            {
                var val = m.Groups[1].Value;
                int parts = 1;
                for (int i = 0; i < val.Length; i++) if (val[i] == '.' || val[i] == '_') parts++;
                if (parts > bestParts || (parts == bestParts && val.Length > bestLen))
                {
                    best = val; bestParts = parts; bestLen = val.Length;
                }
            }

            var canonical = (best ?? "0").Replace('_', '.');

            var segs = canonical.Split('.');
            if (segs.Length < 2) canonical += ".0";
            segs = canonical.Split('.');
            while (segs.Length > 4)
            {
                canonical = string.Join(".", new string[] { segs[0], segs[1], segs[2], segs[3] });
                segs = canonical.Split('.');
            }

            if (Version.TryParse(canonical, out var ver)) return ver;

            var digitsOnly = string.Join(".", System.Text.RegularExpressions.Regex.Matches(canonical, @"\d+"));
            return Version.TryParse(digitsOnly, out var ver2) ? ver2 : null;
        }

        private string GetLatestJar(string folder, string baseName, bool allowUnversionedFallback)
        {
            folder = Path.GetFullPath(folder);
            if (!Directory.Exists(folder)) return null;

            var all = new List<string>();
            foreach (var p in Directory.EnumerateFiles(folder, "*.jar", SearchOption.TopDirectoryOnly))
            {
                var fn = Path.GetFileName(p).ToLowerInvariant();
                if (fn.StartsWith(baseName.ToLowerInvariant())) all.Add(p);
            }
            if (all.Count == 0) return null;

            var withVer = new List<(string path, Version ver)>();
            foreach (var p in all)
            {
                var v = ExtractVersionFromString(Path.GetFileName(p));
                if (v != null) withVer.Add((p, v));
            }
            withVer.Sort((a, b) => b.ver.CompareTo(a.ver));
            if (withVer.Count > 0) return withVer[0].path;

            if (allowUnversionedFallback)
            {
                foreach (var p in all)
                {
                    var name = Path.GetFileName(p).ToLowerInvariant();
                    if (name == $"{baseName}.jar") return p;
                }
                return all[0];
            }

            return null;
        }

        private static async Task<string> GetLatestVersionFromGithubAsync(string url)
        {
            var ver = await GithubRelease.GetLatestRelease(url);

            var tag = (ver.TagName ?? "unknown").Trim();
            if (tag.StartsWith("v", StringComparison.OrdinalIgnoreCase))
                tag = tag.Substring(1);

            return tag;
        }

        private static string TryExtractVersionFromFileName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return null;

            // Contoh cocok:
            // apktool_2.9.3.jar
            // apktool_2.9.3-rc1.jar
            // uber-apk-signer-1.3.0.jar
            // uber-apk-signer-1.3.0-rc1.jar
            var m = Regex.Match(
                fileName,
                @"^(?:apktool_|uber-apk-signer-)(?<ver>[0-9]+(?:\.[0-9]+){1,3}(?:[-\w\.]+)?)\.jar$",
                RegexOptions.IgnoreCase
            );

            return m.Success ? m.Groups["ver"].Value : null;
        }

        private static string Quote(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "\"\"";
            if (s.StartsWith("\"") && s.EndsWith("\"")) return s;
            return $"\"{s}\"";
        }

        private string EscapeForShell(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            return s.Replace("\"", "\\\"").Replace(" ", "\\ ");
        }

        private static string NormalizeVersionForParse(string version)
        {
            // buang suffix pra-rilis seperti -rc1/-beta dsb
            var core = version.Split('-', '+')[0];
            // System.Version butuh 2–4 komponen, tambal dengan .0 jika kurang
            var parts = core.Split('.');
            if (parts.Length == 1) return core + ".0";
            if (parts.Length == 2) return core;
            if (parts.Length > 4) return string.Join('.', parts.Take(4));
            return core;
        }
    }
}