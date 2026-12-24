using SnackShack.Online;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Tells the Google Mobile Ads package this game's AdMob app id, from the Online.json the build robot writes. Without one
/// Google's sample id stays: an app without any id crashes as it starts.
/// </summary>
public class AdsBuild : IPreprocessBuildWithReport
{
    private const string AndroidSample = "ca-app-pub-3940256099942544~3347511713", IosSample = "ca-app-pub-3940256099942544~1458002511";

    // Before the package's own steps
    public int callbackOrder => -100;

    public void OnPreprocessBuild(BuildReport report) => Write(Server.Config.AdmobAndroid, Server.Config.AdmobIos);

    public static void Write(string android, string ios)
    {
        const string path = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";
        var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
        if (settings == null) throw new BuildFailedException(path + " is missing");
        var fields = new SerializedObject(settings);
        fields.FindProperty("adMobAndroidAppId").stringValue = string.IsNullOrEmpty(android) ? AndroidSample : android;
        fields.FindProperty("adMobIOSAppId").stringValue = string.IsNullOrEmpty(ios) ? IosSample : ios;
        fields.FindProperty("userTrackingUsageDescription").stringValue = "This lets the ads you choose to watch be about things you like.";
        fields.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssetIfDirty(settings);
    }
}
