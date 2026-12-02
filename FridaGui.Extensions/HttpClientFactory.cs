using System;
using System.Collections.Concurrent;
using System.Net.Http;

namespace FridaGui.Extensions
{
    public static class HttpClientFactory
    {
        private static readonly ConcurrentDictionary<string, HttpClient> _clients = new ConcurrentDictionary<string, HttpClient>();

        public static HttpClient CreateClient()
        {
            return _clients.GetOrAdd("default", _ =>
            {
                var client = new HttpClient();
                ConfigureDefault(client);
                return client;
            });
        }

        public static HttpClient CreateClient(string name, Action<HttpClient> configure = null)
        {
            return _clients.GetOrAdd(name, _ =>
            {
                var client = new HttpClient();
                configure?.Invoke(client);
                return client;
            });
        }

        private static void ConfigureDefault(HttpClient client)
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("FridaGUI/1.0 (+https://github.com/mohramzi/frida-gui)");
        }

        public static void DisposeAll()
        {
            foreach (var kvp in _clients)
            {
                kvp.Value.Dispose();
            }
            _clients.Clear();
        }
    }
}
