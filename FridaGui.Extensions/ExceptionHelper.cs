using System;
using System.Text;

namespace FridaGui.Extensions
{
    public static class ExceptionHelper
    {
        public static string GetAllMessages(this Exception e)
        {
            if (e == null)
                return string.Empty;

            var sb = new StringBuilder();
            CollectMessagesRecursive(e, sb);
            return sb.ToString().Trim();
        }

        private static void CollectMessagesRecursive(Exception e, StringBuilder sb)
        {
            if (e == null)
                return;

            var cleanMessage = e.Message.Replace("See inner exception for details.", "", StringComparison.OrdinalIgnoreCase).Trim();

            if (sb.Length > 0)
                sb.Append("-->");

            sb.Append(cleanMessage);

            if (e is AggregateException aggEx)
            {
                foreach (var inner in aggEx.InnerExceptions)
                    CollectMessagesRecursive(inner, sb);
            }
            else
            {
                CollectMessagesRecursive(e.InnerException, sb);
            }
        }
    }
}
