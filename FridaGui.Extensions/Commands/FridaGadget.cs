namespace FridaGui.Extensions.Commands
{
    public class FridaGadget
    {
        // ===== Realtime events =====
        public event Action<string> OutputReceived;
        public event Action<string> ErrorReceived;
        public event Action<int> ProcessExited;
        public event Action<string, string> ProcessStarted; // (fileName, arguments)

        // ===== Config =====
        public string DefaultAlias { get; set; } = "release";
        public string TempWorkSuffix { get; set; } = "_frida";
        public string GadgetSoName { get; set; } = "libfrida-gadget.so";
        public string GadgetConfigName { get; set; } = "libfrida-gadget.config.so";

        public string DeviceScriptPath { get; set; } = "/data/local/tmp/agent.js";

        public async Task<FridaGadgetResult> PatchWithFridaGadget(string package, string deviceSerial = null, string abiOverride = null, IProgress<double> progress = null, CancellationToken ct = default)
        {
            var apktoolSetting = SettingApkTool.Read();
            string keystorePassword = apktoolSetting.KeyStorePassword;
            string localScriptPath = Constants.FRIDA_SCRIPT_FILE;

            // Validate inputs
            if (string.IsNullOrWhiteSpace(package)) throw new ArgumentException("package is required.", nameof(package));

            var result = new FridaGadgetResult { Items = new List<FridaGadgetResult.Item>() };

            // Resolve or create script
            var resolvedLocalScript = await ResolveOrCreateDefaultScript(localScriptPath, ct).ConfigureAwait(false);
            result.LocalScript = resolvedLocalScript;
            EmitInfo("Local script: " + resolvedLocalScript);

            // 1) Download gadget (expect an extracted .so)
            EmitInfo("Downloading Frida Gadget…");
            string gadgetPath = await FridaServerDownloader.DownloadLatestFridaServer(
                serial: deviceSerial,
                abiOverride: abiOverride,
                progress: progress,
                cancellationToken: ct
            ).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(gadgetPath) || !File.Exists(gadgetPath))
                throw new FileNotFoundException("Frida gadget file not found after download.", gadgetPath);

            gadgetPath = Unzipper.UnzipToFile(gadgetPath, GadgetSoName);
            result.GadgetPath = gadgetPath;
            EmitInfo("Gadget path: " + gadgetPath);

            // 2) Pull APK(s)
            EmitInfo($"Pulling APK(s) of {package}{(string.IsNullOrEmpty(deviceSerial) ? "" : $" on {deviceSerial}")} …");
            var pull = await AdbServices.PullAppFile(package, deviceSerial).ConfigureAwait(false);
            if (!pull.logs.Contains("/data/app/~~"))
                throw new Exception($"Pulling file {package} failed:\r\n{pull.logs}");

            result.FilePath = pull.path;
            result.PullLogs = pull.logs ?? string.Empty;

            var apkList = ResolveApkList(pull.path);
            if (apkList == null || apkList.Count == 0)
                throw new InvalidOperationException("No .apk files found to process. Logs:\n" + (result.PullLogs ?? "<empty>"));

            result.FileNames = apkList;
            // 3) Push script to device (once)
            EmitInfo($"Pushing script to device once: {resolvedLocalScript} → {DeviceScriptPath}");
            var pushLog = await AdbServices.PushFile(resolvedLocalScript, DeviceScriptPath, deviceSerial).ConfigureAwait(false);
            if (!pushLog.Contains("1 file pushed"))
                throw new Exception($"Pushing file {resolvedLocalScript} to {DeviceScriptPath} failed:\r\n{pushLog}");

            result.ScriptPushLogs = pushLog ?? string.Empty;
            await AdbServices.Chmod(644, DeviceScriptPath, deviceSerial).ConfigureAwait(false);

            // 4/5) Process each APK (fail-fast: stop on first error)
            foreach (var apk in apkList)
            {
                ct.ThrowIfCancellationRequested();

                if (!File.Exists(apk))
                    throw new FileNotFoundException("Input APK not found or not readable.", apk);

                var item = new FridaGadgetResult.Item { SourceApk = apk };
                result.Items.Add(item);

                var apkDir = Path.GetDirectoryName(apk) ?? Environment.CurrentDirectory;
                var apkName = Path.GetFileNameWithoutExtension(apk);
                var workDir = Path.Combine(apkDir, apkName);

                var tool = new ApkTool();
                tool.OutputReceived += (s) => EmitInfo(s);
                tool.ErrorReceived += (s) => EmitError(s);
                tool.ProcessExited += (c) => ProcessExited?.Invoke(c);
                tool.ProcessStarted += (f, a) => ProcessStarted?.Invoke(f, a);

                // Decompile
                EmitInfo($"Decompiling: {apk} → {workDir}");
                item.DecompileDir = workDir;
                var decompile = await tool.Decompile(apk, ct).ConfigureAwait(false);
                var dExit = decompile.ExitCode;
                item.DecompileExitCode = dExit;
                if (dExit != 0)
                {
                    item.Error = "Decompile failed.";
                    throw new InvalidOperationException($"Decompile failed (exit code {dExit}) for {apk}.");
                }

                // Pick ABI and inject gadget + config
                var targetAbi = PickTargetAbi(workDir, abiOverride, gadgetPath);
                var libDir = Path.Combine(workDir, "lib", targetAbi);

                // Copy gadget -> lib/<abi>/libfrida-gadget.so
                var gadgetDst = Path.Combine(libDir, GadgetSoName);
                File.Copy(gadgetPath, gadgetDst, true);

                // Write config JSON next to .so
                var configJson = "{"
                    + "\"interaction\":{"
                    + "\"type\":\"script\","
                    + "\"path\":\"" + DeviceScriptPath.Replace("\\", "/") + "\","
                    + "\"on_change\":\"ignore\","
                    + "\"on_load\":\"resume\""
                    + "},"
                    + "\"runtime\":\"v8\""
                    + "}";

                var configDst = Path.Combine(libDir, GadgetConfigName);
                await File.WriteAllTextAsync(configDst, configJson, ct).ConfigureAwait(false);

                item.InjectedTo = gadgetDst;
                EmitInfo("Injected gadget: " + gadgetDst);
                EmitInfo("Config written: " + configDst);

                // Patch smali to ensure System.loadLibrary("frida-gadget") gets called on startup
                EmitInfo("Patching smali to load frida-gadget at startup…");
                var smaliPatched = TryPatchSmaliLoadLibrary(workDir, "frida-gadget");
                if (!smaliPatched)
                {
                    item.Error = "Smali patch failed or target not found.";
                    throw new InvalidOperationException("Smali patch failed or target class/method not found.");
                }

                EmitInfo("Smali patch applied.");

                // Compile (unsigned)
                EmitInfo($"Compiling: {workDir}");
                var compile = await tool.Compile(workDir, forceAll: true, ct: ct).ConfigureAwait(false);
                var cExit = compile.ExitCode;
                var unsignedApk = compile.OutputPath;
                item.CompileExitCode = cExit;
                if (cExit != 0)
                {
                    item.Error = "Compile failed.";
                    throw new InvalidOperationException($"Compile failed (exit code {cExit}) for {workDir}.");
                }

                // Zipalign + Sign (Google build-tools)
                EmitInfo($"Zipalign & Sign: {unsignedApk}");
                var sExit = await tool.SignWithGoogleAndVerify(unsignedApk, ct).ConfigureAwait(false);
                item.SignExitCode = sExit ? 0 : 1;
                item.SignedApk = string.Empty;

                if (!sExit)
                {
                    item.Error = "Sign failed.";
                    throw new InvalidOperationException($"Sign failed for {unsignedApk}. Check keystore path/password and build-tools.");
                }

                EmitInfo("DONE");
            }

            return result;
        }

        private void EmitInfo(string s) { OutputReceived?.Invoke(s); }
        private void EmitError(string s) { ErrorReceived?.Invoke(s); }

        private List<string> ResolveApkList(string pulledPath)
        {
            var list = new List<string>();
            if (string.IsNullOrWhiteSpace(pulledPath)) return list;

            if (File.Exists(pulledPath) && string.Equals(Path.GetExtension(pulledPath), ".apk", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(pulledPath);
                return list;
            }

            if (Directory.Exists(pulledPath))
            {
                // search recursively to catch base.apk and split APKs
                foreach (var p in Directory.EnumerateFiles(pulledPath, "*.apk", SearchOption.AllDirectories))
                    list.Add(p);
            }
            return list;
        }

        private string PickTargetAbi(string decompileDir, string abiOverride, string gadgetPath)
        {
            if (!string.IsNullOrWhiteSpace(abiOverride)) return abiOverride;

            var libRoot = Path.Combine(decompileDir, "lib");
            if (Directory.Exists(libRoot))
            {
                var dirs = new List<string>(Directory.EnumerateDirectories(libRoot));
                string pick = dirs.Find(d => d.EndsWith("arm64-v8a", StringComparison.OrdinalIgnoreCase))
                           ?? dirs.Find(d => d.EndsWith("armeabi-v7a", StringComparison.OrdinalIgnoreCase))
                           ?? dirs.Find(d => d.EndsWith("x86_64", StringComparison.OrdinalIgnoreCase))
                           ?? dirs.Find(d => d.EndsWith("x86", StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrEmpty(pick)) return Path.GetFileName(pick);
            }

            var fn = (Path.GetFileName(gadgetPath) ?? "").ToLowerInvariant();
            if (fn.Contains("arm64") || fn.Contains("aarch64")) return "arm64-v8a";
            if (fn.Contains("armeabi") || fn.Contains("armv7") || fn.Contains("arm-")) return "armeabi-v7a";
            if (fn.Contains("x86_64")) return "x86_64";
            if (fn.Contains("x86")) return "x86";
            return "arm64-v8a";
        }

        private bool TryPatchSmaliLoadLibrary(string decompileDir, string libBaseName)
        {
            try
            {
                var manifestPath = Path.Combine(decompileDir, "AndroidManifest.xml");
                if (!File.Exists(manifestPath))
                {
                    EmitError("AndroidManifest.xml not found; skipping smali patch.");
                    return false;
                }

                var doc = new System.Xml.XmlDocument();
                doc.Load(manifestPath);

                var manifestNode = doc.SelectSingleNode("/manifest");
                var pkg = manifestNode?.Attributes?["package"]?.Value ?? "";

                var ns = new System.Xml.XmlNamespaceManager(doc.NameTable);
                ns.AddNamespace("android", "http://schemas.android.com/apk/res/android");

                string appClass = null;
                var appNode = doc.SelectSingleNode("/manifest/application", ns);
                if (appNode?.Attributes?["android:name"] != null)
                    appClass = appNode.Attributes["android:name"].Value;

                string fqApp = NormalizeClassName(pkg, appClass);
                string fqActivity = null;

                EmitInfo("App class found: " + appClass);
                if (fqApp == null)
                {
                    var acts = doc.SelectNodes("/manifest/application/activity", ns);
                    if (acts != null)
                    {
                        foreach (System.Xml.XmlNode a in acts)
                        {
                            var hasMain = a.SelectSingleNode("intent-filter/action[@android:name='android.intent.action.MAIN']", ns) != null;
                            var hasLauncher = a.SelectSingleNode("intent-filter/category[@android:name='android.intent.category.LAUNCHER']", ns) != null;
                            if (hasMain && hasLauncher)
                            {
                                var nameAttr = a.Attributes?["android:name"];
                                var name = nameAttr?.Value;
                                fqActivity = NormalizeClassName(pkg, name);
                                break;
                            }
                        }
                    }
                }

                string targetClass = fqApp ?? fqActivity;
                if (string.IsNullOrWhiteSpace(targetClass))
                {
                    EmitError("No Application or launcher Activity found; skipping smali patch.");
                    return false;
                }

                EmitInfo("Target class found: " + targetClass);

                string relPath = targetClass.Replace('.', '/') + ".smali";
                string smaliPath = FindInSmaliDirs(decompileDir, relPath);
                if (smaliPath == null)
                {
                    EmitError("Smali file not found for: " + targetClass);
                    return false;
                }

                EmitInfo("Smali path found: " + smaliPath);

                string[] candidateMethods = fqApp != null
                    ? new[] { ".method public onCreate()V", ".method protected onCreate()V" }
                    : new[] { ".method public onCreate(Landroid/os/Bundle;)V", ".method protected onCreate(Landroid/os/Bundle;)V" };

                var lines = new List<string>(File.ReadAllLines(smaliPath));
                int mStart = -1, mEnd = -1, localsIdx = -1, registersIdx = -1;

                foreach (var sig in candidateMethods)
                {
                    mStart = lines.FindIndex(l => l.Trim().StartsWith(sig));
                    if (mStart >= 0)
                    {
                        for (int i = mStart + 1; i < lines.Count; i++)
                        {
                            var t = lines[i].Trim();
                            if (t.StartsWith(".end method")) { mEnd = i; break; }
                            if (localsIdx < 0 && t.StartsWith(".locals")) localsIdx = i;
                            if (registersIdx < 0 && t.StartsWith(".registers")) registersIdx = i;
                        }
                        break;
                    }
                }

                if (mStart < 0 || mEnd < 0)
                {
                    EmitError("onCreate method not found to patch in: " + smaliPath);
                    return false;
                }

                if (localsIdx >= 0)
                {
                    var parts = lines[localsIdx].Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length == 2 && int.TryParse(parts[1], out var n))
                        if (n < 1) lines[localsIdx] = lines[localsIdx].Replace(parts[1], "1");
                }
                else if (registersIdx >= 0)
                {
                    var parts = lines[registersIdx].Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length == 2 && int.TryParse(parts[1], out var r))
                        lines[registersIdx] = lines[registersIdx].Replace(parts[1], (r + 1).ToString());
                }
                else
                {
                    lines.Insert(mStart + 1, "    .locals 1");
                    mEnd++;
                }

                int injectIdx = (localsIdx >= 0 ? localsIdx : (registersIdx >= 0 ? registersIdx : mStart)) + 1;

                var snippet = new[]
                {
                "    const-string v0, \"" + libBaseName + "\"",
                "    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V"
                };

                lines.InsertRange(injectIdx, snippet);
                File.WriteAllLines(smaliPath, lines.ToArray());

                return true;
            }
            catch (Exception ex)
            {
                EmitError("Smali patch failed: " + ex.Message);
                return false;
            }
        }

        private static string NormalizeClassName(string pkg, string cls)
        {
            if (string.IsNullOrWhiteSpace(cls)) return null;
            if (cls.StartsWith(".")) return pkg + cls;
            if (cls.IndexOf(".", StringComparison.Ordinal) < 0) return string.IsNullOrWhiteSpace(pkg) ? cls : (pkg + "." + cls);
            return cls;
        }

        private string FindInSmaliDirs(string decompileDir, string relativeSmaliPath)
        {
            foreach (var dir in Directory.EnumerateDirectories(decompileDir, "smali*", SearchOption.TopDirectoryOnly))
            {
                var p = Path.Combine(dir, relativeSmaliPath);
                if (File.Exists(p)) return p;
            }
            return null;
        }

        private async Task<string> ResolveOrCreateDefaultScript(string localScriptPath, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(localScriptPath) && File.Exists(localScriptPath))
                return Path.GetFullPath(localScriptPath);

            var baseFrida = Path.Combine(AppContext.BaseDirectory, Constants.FRIDA_SCRIPT_FILE);
            if (File.Exists(baseFrida))
                return baseFrida;

            var tempFrida = Path.Combine(Path.GetTempPath(), Constants.FRIDA_SCRIPT_FILE);
            var minimal = "// default agent.js (auto-generated)\n" +
                          "Java.perform(function(){\n" +
                          "  console.log('[agent] script loaded');\n" +
                          "});\n";
            await File.WriteAllTextAsync(tempFrida, minimal, ct).ConfigureAwait(false);
            return tempFrida;
        }

        // ===== Result DTO =====
        public class FridaGadgetResult
        {
            public List<string> FileNames { get; set; }
            public string FilePath { get; set; }
            public string GadgetPath { get; set; }
            public string LocalScript { get; set; }
            public string PullLogs { get; set; }
            public string ScriptPushLogs { get; set; }
            public List<Item> Items { get; set; }

            public class Item
            {
                public string SourceApk { get; set; }
                public string DecompileDir { get; set; }
                public string InjectedTo { get; set; }
                public string SignedApk { get; set; }
                public int DecompileExitCode { get; set; }
                public int CompileExitCode { get; set; }
                public int SignExitCode { get; set; }
                public string Error { get; set; }
            }
        }
    }
}