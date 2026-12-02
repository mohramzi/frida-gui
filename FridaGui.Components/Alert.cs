using FridaGui.Extensions;

namespace FridaGui.Components
{
    public class Alert
    {
        public static void Information(string message)
        {
            MessageBox.Show(message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warning(string message)
        {
            MessageBox.Show(message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        public static bool Question(string message)
        {
            DialogResult box = MessageBox.Show(message, Application.ProductName, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            return box == DialogResult.OK;
        }

        public static void Error(string message)
        {
            MessageBox.Show(message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Error(Exception ex)
        {
            MessageBox.Show(Messages(ex), Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Stop(Exception ex)
        {
            MessageBox.Show(Messages(ex), Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        public static void Stop(string message)
        {
            MessageBox.Show(message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        private static string Messages(Exception exception)
        {
            var ms = new List<string>() { exception.Message };
            var ex = exception;
            while (ex.InnerException != null)
            {
                ex = ex.InnerException;
                if (ex.GetAllMessages().Contains("See the inner exception"))
                    continue;

                if (!ms.Contains(ex.GetAllMessages()))
                {
                    ms.Add(ex.GetAllMessages());
                }
            }
            return String.Join("\r\n", ms.ToArray());
        }
    }

}
