using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SnackShack.Shared;
using UnityEngine;
using UnityEngine.Networking;

namespace SnackShack.Online
{
    // What goes to and comes from the server. link.xml keeps these from being stripped out of phone builds.
    public sealed class Session
    {
        public string UserId, Email, AccessToken, RefreshToken;
        public DateTimeOffset AccessTokenExpiresAt;
        public bool EmailVerified, IsNew;
    }

    public sealed class AccountInfo
    {
        public string UserId, Email;
        public bool HasPassword, EmailVerified;
        public List<string> Logins = new List<string>();
    }

    public sealed class SyncRequest
    {
        public List<GameOp> Ops = new List<GameOp>();
        public string Platform, AppVersion;
    }

    public sealed class RejectedOp { public string Id, Error; }

    public sealed class SyncResponse
    {
        public PlayerState State;
        public GameConfig Config;
        public List<RejectedOp> Rejected = new List<RejectedOp>();
        public long Now;
    }

    /// <summary>The build robot writes Resources/Online.json. Without it there is no server, and the game needs no account.</summary>
    public sealed class OnlineConfig { public string Api = "", AdmobAndroid = "", AdmobIos = ""; }

    public sealed class Problem
    {
        public string Title;
        public Dictionary<string, string[]> Errors;
    }

    /// <summary>What came back. Status 0: the server couldn't be reached.</summary>
    public struct Reply<T>
    {
        public T Value;
        public long Status;
        public string Error;
        public bool Ok => Status >= 200 && Status < 300;
        public bool Offline => Status == 0;
    }

    /// <summary>Talks to SnackShack.Api.</summary>
    public static class Server
    {
        private static OnlineConfig config;

        public static OnlineConfig Config
        {
            get
            {
                if (config != null) return config;
                var file = Resources.Load<TextAsset>("Online");
                try { config = file != null ? JsonConvert.DeserializeObject<OnlineConfig>(file.text) : null; }
                catch (JsonException e) { Debug.LogWarning("Online.json can't be read: " + e.Message); }
                config = config ?? new OnlineConfig();
#if UNITY_EDITOR
                // For trying the game against a server on this computer.
                string local = UnityEditor.EditorPrefs.GetString("SnackShackApi", "");
                if (local != "") config.Api = local;
#endif
                config.Api = (config.Api ?? "").TrimEnd('/');
                return config;
            }
        }

        public static bool On => Config.Api != "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => config = null;

        public static async Task<Reply<T>> Send<T>(string method, string path, object body = null, string token = null)
        {
            using (var request = new UnityWebRequest(Config.Api + "/api/" + path, method))
            {
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = 20;
                if (body != null)
                {
                    request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(body)));
                    request.SetRequestHeader("Content-Type", "application/json");
                }
                if (token != null) request.SetRequestHeader("Authorization", "Bearer " + token);

                var done = new TaskCompletionSource<bool>();
                request.SendWebRequest().completed += _ => done.TrySetResult(true);
                await done.Task;

                var reply = new Reply<T> { Status = request.responseCode };
                if (request.result == UnityWebRequest.Result.ConnectionError)
                {
                    reply.Status = 0;
                    reply.Error = "Can't reach the server. Check your internet connection.";
                    return reply;
                }
                string text = request.downloadHandler.text;
                try
                {
                    if (reply.Ok) reply.Value = string.IsNullOrEmpty(text) ? default : JsonConvert.DeserializeObject<T>(text);
                    else reply.Error = Say(JsonConvert.DeserializeObject<Problem>(text), reply.Status);
                }
                catch (JsonException)
                {
                    // Not our server's answer: a hotel's sign-in page, or a proxy's error page.
                    if (reply.Ok) reply.Status = 502;
                    reply.Error = Say(null, reply.Status);
                }
                return reply;
            }
        }

        private static string Say(Problem problem, long status)
        {
            if (problem?.Errors != null)
                foreach (string[] lines in problem.Errors.Values)
                    if (lines != null && lines.Length > 0) return lines[0];
            if (status == 429) return !string.IsNullOrEmpty(problem?.Title) ? problem.Title : "Too many tries. Wait a minute.";
            return !string.IsNullOrEmpty(problem?.Title) ? problem.Title : "Something went wrong. Please try again.";
        }
    }
}
