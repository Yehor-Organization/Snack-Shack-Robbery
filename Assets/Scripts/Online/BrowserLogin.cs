using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace SnackShack.Online
{
    /// <summary>Which sign-ins the server has on.</summary>
    public sealed class SignInOptions { public string GoogleClientId = null, AppleServicesId = null, MicrosoftClientId = null; }

    public sealed class BrowserToken { public string Provider = null, IdToken = null; }

    /// <summary>
    /// Google, Apple and Microsoft, in the device's own browser. The answer comes back as a link: phones and Macs open the
    /// game with it (snackshack-auth://), and on Windows the browser calls a port the game listens on meanwhile. The phone may
    /// have closed the game by then, so what it was waiting for is written down.
    /// </summary>
    public static class BrowserLogin
    {
        private sealed class Wait
        {
            public string State = "", Verifier = "";
            /// <summary>For the account that's signed in, and not to sign in with.</summary>
            public bool Linking = false;
            public long Until = 0;
        }

        private const string Key = "BrowserLogin";
        private static SignInOptions options;
        private static TcpListener listener;

        /// <summary>It's over: what went wrong, or null, and whether it was for linking.</summary>
        public static event Action<string, bool> Done;

        /// <summary>Opens the page. Tests put something else here.</summary>
        public static Action<string> OpenPage = Application.OpenURL;

        /// <summary>The names of the sign-ins that are on, as far as is known yet.</summary>
        public static List<string> Providers
        {
            get
            {
                var on = new List<string>();
                if (!string.IsNullOrEmpty(options?.GoogleClientId)) on.Add("Google");
                if (!string.IsNullOrEmpty(options?.AppleServicesId)) on.Add("Apple");
                if (!string.IsNullOrEmpty(options?.MicrosoftClientId)) on.Add("Microsoft");
                return on;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            options = null;
            Done = null;
            OpenPage = Application.OpenURL;
            StopListening();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
            Application.deepLinkActivated += Came;
            // The link itself may have started the game.
            if (!string.IsNullOrEmpty(Application.absoluteURL)) Came(Application.absoluteURL);
        }

        /// <summary>Asks the server which are on. True when that's news.</summary>
        public static async Task<bool> Ask()
        {
            if (options != null || !Server.On) return false;
            Reply<SignInOptions> reply = await Server.Send<SignInOptions>("GET", "auth/providers");
            if (!reply.Ok || reply.Value == null || options != null) return false;
            options = reply.Value;
            return Providers.Count > 0;
        }

        public static void Go(string provider, bool linking)
        {
            var wait = new Wait { State = Secret(), Verifier = Secret(), Linking = linking, Until = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 600 };
            PlayerPrefs.SetString(Key, JsonConvert.SerializeObject(wait));
            PlayerPrefs.Save();
            string to = "app";
#if UNITY_EDITOR || UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX
            try { to = Listen().ToString(); }
            catch (SocketException e)
            {
                Debug.LogWarning("Can't listen for the browser: " + e.Message);
                Done?.Invoke("The browser can't reach the game on this computer. Use your email instead.", linking);
                return;
            }
#endif
            string challenge;
            using (SHA256 sha = SHA256.Create()) challenge = Text(sha.ComputeHash(Encoding.UTF8.GetBytes(wait.Verifier)));
            OpenPage($"{Server.Config.Api}/api/auth/{provider.ToLowerInvariant()}/start?to={to}&challenge={challenge}&state={wait.State}");
        }

        /// <summary>A link came in. Anything that isn't the answer to our own question is ignored.</summary>
        private static async void Came(string link)
        {
            string saved = PlayerPrefs.GetString(Key, "");
            if (saved == "") return;
            Wait wait;
            try { wait = JsonConvert.DeserializeObject<Wait>(saved); }
            catch (JsonException) { wait = null; }
            Dictionary<string, string> said = Read(link);
            if (wait == null || !said.TryGetValue("state", out string state) || state != wait.State) return;
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
            StopListening();
            string error;
            if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > wait.Until) error = "That took too long. Please try again.";
            else if (!said.TryGetValue("code", out string code)) error = "That didn't work. Please try again.";
            else
            {
                Reply<BrowserToken> token = await Server.Send<BrowserToken>("POST", "auth/browser/token", new { Code = code, wait.Verifier });
                error = !token.Ok ? token.Error
                    : wait.Linking ? await Account.Link(token.Value.Provider, token.Value.IdToken)
                    : await Account.LoginWith(token.Value.Provider, token.Value.IdToken);
            }
            Done?.Invoke(error, wait.Linking);
        }

        private static Dictionary<string, string> Read(string link)
        {
            var said = new Dictionary<string, string>();
            int from = link.IndexOf('?');
            if (from < 0) return said;
            foreach (string part in link.Substring(from + 1).Split('&'))
            {
                int middle = part.IndexOf('=');
                if (middle > 0) said[part.Substring(0, middle)] = Uri.UnescapeDataString(part.Substring(middle + 1));
            }
            return said;
        }

        // ------------------------------------------------------------ Windows
        private static int Listen()
        {
            StopListening();
            // Only this computer can reach it.
            listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            Answer(listener);
            return ((IPEndPoint)listener.LocalEndpoint).Port;
        }

        private static void StopListening()
        {
            listener?.Stop();
            listener = null;
        }

        private static async void Answer(TcpListener mine)
        {
            while (listener == mine)
            {
                try
                {
                    using (TcpClient browser = await mine.AcceptTcpClientAsync())
                    using (NetworkStream stream = browser.GetStream())
                    {
                        var buffer = new byte[4096];
                        // Browsers open spare connections and say nothing on them.
                        Task<int> reading = stream.ReadAsync(buffer, 0, buffer.Length);
                        if (await Task.WhenAny(reading, Task.Delay(2000)) != reading) continue;
                        string[] asked = Encoding.ASCII.GetString(buffer, 0, await reading).Split(' ');
                        bool answer = asked.Length > 1 && asked[0] == "GET" && asked[1].StartsWith("/?state=");
                        string page = answer
                            ? "<!doctype html><meta charset=\"utf-8\"><title>Snack Shack Robbery</title><body style=\"font:20px system-ui,sans-serif;background:#fdf1d6;color:#24181a;text-align:center;padding-top:18vh\"><h1>All done</h1><p>You can close this page and go back to the game.</p>"
                            : "";
                        byte[] bytes = Encoding.UTF8.GetBytes(page);
                        byte[] head = Encoding.ASCII.GetBytes($"HTTP/1.1 {(answer ? "200 OK" : "404 Not Found")}\r\nContent-Type: text/html; charset=utf-8\r\nContent-Length: {bytes.Length}\r\nConnection: close\r\n\r\n");
                        await stream.WriteAsync(head, 0, head.Length);
                        await stream.WriteAsync(bytes, 0, bytes.Length);
                        if (answer) Came(asked[1]);
                    }
                }
                catch (ObjectDisposedException) { return; }
                catch (Exception e) when (e is IOException || e is SocketException || e is InvalidOperationException)
                {
                    if (listener != mine) return;
                }
            }
        }

        private static string Secret()
        {
            var bytes = new byte[32];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create()) random.GetBytes(bytes);
            return Text(bytes);
        }

        private static string Text(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}
