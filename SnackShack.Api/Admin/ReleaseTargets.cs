using AppSkeleton.Server.Deployments;

namespace SnackShack.Api.Admin;

/// <summary>
/// The parts published on their own, for the admin web's Deployments screen (AppSkeleton.Server: which commits each part
/// ships, and what it still has to): the API, the admin web, the website, and the game on each platform (PublishApp.yml's build jobs,
/// tagged android, windows, ios and macos when they ship).
/// </summary>
public static class SnackShackReleaseTargets
{
    static ReleaseTarget Game(string id, string name) =>
        new(id, name, "Game", "build-" + id, ["Assets/", "Packages/", "ProjectSettings/", "Build/", ".github/workflows/PublishApp.yml"], [], Before: "version");

    static ReleaseTarget Server(string id, string name, string job, params string[] files) => new(id, name, "Server", job, files, []);

    public static readonly ReleaseTarget[] All =
    [
        Server("api", "API", "deploy-api", "SnackShack.Api/", "Assets/Scripts/Online/Shared/", ".github/workflows/PublishApi.yml"),
        Server("admin", "Admin web", "deploy-admin-web", "SnackShack.AdminWeb/", ".github/workflows/PublishAdminWeb.yml"),
        Server("web", "Website", "deploy-web", "SnackShack.Web/", ".github/workflows/PublishWeb.yml"),
        Game("android", "Android"), Game("windows", "Windows"), Game("ios", "iOS"), Game("macos", "macOS"),
    ];
}
