
namespace FridaGui.Extensions.Commands
{
    public static class CommandHelper
    {
        public static Task WaitForExitAsync(this Process process, CancellationToken cancellationToken = default)
        {
            if (cancellationToken.IsCancellationRequested) return Task.FromCanceled(cancellationToken);

            var tcs = new TaskCompletionSource<object>();
            process.EnableRaisingEvents = true;
            process.Exited += (s, e) => tcs.TrySetResult(null);

            cancellationToken.Register(() =>
            {
                try { process.Kill(); } catch { /* ignore */ }
                tcs.TrySetCanceled();
            });

            return tcs.Task;
        }

        // Tokenizer: handles "quoted strings" and 'single-quoted' strings and unquoted tokens
        public static List<string> TokenizeCommandLine(string commandLine)
        {
            var list = new List<string>();
            if (string.IsNullOrEmpty(commandLine)) return list;

            // Matches tokens that are double-quoted, single-quoted, or unquoted.
            var matches = Regex.Matches(commandLine,
                @"(?<=\s|^)(?:""(?<q>(?:\\.|[^""])*)""|'(?<q>(?:\\.|[^'])*)'|(?<q>[^\s""]+))",
                RegexOptions.Compiled);

            foreach (Match m in matches)
            {
                // Unescape any escaped quotes/backslashes inside quoted tokens
                var token = m.Groups["q"].Value;
                token = token.Replace("\\\"", "\"").Replace("\\'", "'").Replace("\\\\", "\\");
                list.Add(token);
            }

            return list;
        }

        // Escape arg for ProcessStartInfo.Arguments if it contains spaces or quotes
        public static string EscapeArgIfNeeded(string arg)
        {
            if (string.IsNullOrEmpty(arg)) return "\"\"";
            if (arg.Contains(' ') || arg.Contains('"'))
            {
                // wrap in double quotes and escape inner double quotes
                return $"\"{arg.Replace("\"", "\\\"")}\"";
            }

            return arg;
        }
    }

    public sealed class CommandPrompt
    {
        public static async Task<string> Run(string command, Action<ProcessMessage> subscribe = null)
        {
            if (string.IsNullOrWhiteSpace(command))
                throw new ArgumentException("command must not be empty", nameof(command));

            var tokens = CommandHelper.TokenizeCommandLine(command);
            if (tokens.Count == 0)
                throw new ArgumentException("command contains no tokens", nameof(command));

            string filename = tokens[0] == "adb" ? Constants.ADB_FILE : tokens[0];
            var argumentsTokens = tokens.Skip(1).ToList();

            var psi = new ProcessStartInfo
            {
                FileName = filename,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

#if NETCOREAPP || NET5_0_OR_GREATER
            foreach (var t in argumentsTokens)
                psi.ArgumentList.Add(t);
#else
        if (argumentsTokens.Count > 0)
            psi.Arguments = string.Join(" ", argumentsTokens.Select(CommandHelper.EscapeArgForSingleString));
#endif

            using var process = new Process { StartInfo = psi, EnableRaisingEvents = true };

            var stdoutSb = new StringBuilder();
            var stderrSb = new StringBuilder();

            process.OutputDataReceived += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(e.Data)) return;

                stdoutSb.AppendLine(e.Data);
                SafeSubscribe(subscribe, new ProcessMessage(e.Data, isError: false));
            };

            process.ErrorDataReceived += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(e.Data)) return;

                stderrSb.AppendLine(e.Data);
                SafeSubscribe(subscribe, new ProcessMessage(e.Data, isError: true));
            };

            try
            {
                if (!process.Start())
                    throw new InvalidOperationException("Failed to start process.");

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                await WaitForExitAsyncCompat(process).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // kirimkan exception message ke subscriber sebagai error sebelum melempar kembali
                SafeSubscribe(subscribe, new ProcessMessage(ex.Message, isError: true));
                throw;
            }

            var outText = stdoutSb.ToString().Trim();
            var errText = stderrSb.ToString().Trim();

            return $"{outText}\r\n{errText}".Trim();
        }

        private static void SafeSubscribe(Action<ProcessMessage> subscribe, ProcessMessage msg)
        {
            if (subscribe == null) return;
            try
            {
                subscribe.Invoke(msg);
            }
            catch
            {
                // swallow exceptions from subscriber to avoid crashing the runner
            }
        }

        private static Task WaitForExitAsyncCompat(Process process)
        {
#if NET5_0_OR_GREATER || NETCOREAPP3_1_OR_GREATER
            return process.WaitForExitAsync();
#else
        var tcs = new TaskCompletionSource<object>();
        void Handler(object s, EventArgs e) => tcs.TrySetResult(null);

        if (process.HasExited)
            return Task.CompletedTask;

        process.Exited += Handler;

        return tcs.Task.ContinueWith(t =>
        {
            process.Exited -= Handler;
            return (object)null;
        }, TaskScheduler.Default);
#endif
        }
    }
}
