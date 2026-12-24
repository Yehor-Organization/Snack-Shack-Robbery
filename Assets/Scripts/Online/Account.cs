using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace SnackShack.Online
{
    /// <summary>Who is playing. Signing in needs the internet once; after that the game works without it.</summary>
    public static class Account
    {
        private const string Key = "Session";
        private static Session session;
        private static bool loaded;
        private static Task<bool> refreshing;

        public static Session Session
        {
            get
            {
                if (loaded) return session;
                loaded = true;
                string saved = PlayerPrefs.GetString(Key, "");
                try { session = saved == "" ? null : JsonConvert.DeserializeObject<Session>(saved); }
                catch (JsonException) { session = null; }
                return session;
            }
        }

        public static bool SignedIn => Session != null;

        /// <summary>The game can't be played yet.</summary>
        public static bool Needed => Server.On && !SignedIn;

        /// <summary>The server ended the session. The game goes on, but nothing is saved online until they sign in again.</summary>
        public static bool Expired { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            session = null;
            loaded = false;
            refreshing = null;
            Expired = false;
        }

        private static void Keep(Session made)
        {
            session = made;
            loaded = true;
            Expired = false;
            if (made == null) PlayerPrefs.DeleteKey(Key);
            else PlayerPrefs.SetString(Key, JsonConvert.SerializeObject(made));
            PlayerPrefs.Save();
        }

        // Each of these gives back null, or what went wrong.
        public static Task<string> Register(string email, string password) => Enter("auth/register", new { Email = email, Password = password });
        public static Task<string> Login(string email, string password) => Enter("auth/login", new { Email = email, Password = password });
        public static Task<string> ResetPassword(string email, string code, string password) => Enter("auth/password/reset", new { Email = email, Code = code, NewPassword = password });

        public static Task<string> LoginWith(string provider, string idToken) => Enter("auth/" + provider, new { IdToken = idToken });

        /// <summary>Links a Google, Apple or Microsoft account, so either way signs in to this game.</summary>
        public static async Task<string> Link(string provider, string idToken) => (await Send<object>("POST", "account/logins/" + provider, new { IdToken = idToken })).Error;
        public static async Task<string> Unlink(string provider) => (await Send<object>("DELETE", "account/logins/" + provider.ToLowerInvariant())).Error;

        public static async Task<string> ForgotPassword(string email) => (await Server.Send<object>("POST", "auth/password/forgot", new { Email = email })).Error;

        private static async Task<string> Enter(string path, object body)
        {
            Reply<Session> reply = await Server.Send<Session>("POST", path, body);
            if (!reply.Ok) return reply.Error;
            Keep(reply.Value);
            Progress.Open();
            await Progress.Sync();
            return null;
        }

        /// <summary>What isn't on the server yet stays on this device, for when they sign in here again.</summary>
        public static async Task SignOut()
        {
            Session old = session;
            await Progress.Sync();
            Keep(null);
            Progress.Open();
            if (old != null) await Server.Send<object>("POST", "auth/logout", new { old.RefreshToken });
        }

        public static async Task<string> Delete()
        {
            Reply<object> reply = await Send<object>("DELETE", "account");
            if (!reply.Ok) return reply.Error;
            Progress.Forget();
            Keep(null);
            Progress.Open();
            return null;
        }

        public static Task<Reply<AccountInfo>> Info() => Send<AccountInfo>("GET", "account");
        public static async Task<string> SendCode() => (await Send<object>("POST", "account/verify-email/send")).Error;

        public static async Task<string> VerifyEmail(string code)
        {
            Reply<object> reply = await Send<object>("POST", "account/verify-email", new { Code = code });
            if (!reply.Ok) return reply.Error;
            session.EmailVerified = true;
            Keep(session);
            return null;
        }

        /// <summary>A request as the signed-in player. Renews the session when it has run out.</summary>
        public static async Task<Reply<T>> Send<T>(string method, string path, object body = null)
        {
            if (Session == null || Expired) return new Reply<T> { Status = 401, Error = "Please sign in again." };
            if (session.AccessTokenExpiresAt < DateTimeOffset.UtcNow.AddSeconds(30)) await Renew();
            if (Session == null || Expired) return new Reply<T> { Status = 401, Error = "Please sign in again." };
            Reply<T> reply = await Server.Send<T>(method, path, body, session.AccessToken);
            // The device's clock can be wrong, so the server has the last word on what has run out.
            if (reply.Status != 401 || !await Renew()) return reply;
            return await Server.Send<T>(method, path, body, session.AccessToken);
        }

        /// <summary>One at a time: a refresh token only works once.</summary>
        private static Task<bool> Renew()
        {
            if (refreshing == null || refreshing.IsCompleted) refreshing = RenewNow();
            return refreshing;
        }

        private static async Task<bool> RenewNow()
        {
            Session old = session;
            Reply<Session> reply = await Server.Send<Session>("POST", "auth/refresh", new { old.RefreshToken });
            // Signed out, or in as someone else, meanwhile.
            if (session != old) return false;
            if (reply.Ok) Keep(reply.Value);
            else if (reply.Status == 401) Expired = true;
            return reply.Ok;
        }
    }
}
