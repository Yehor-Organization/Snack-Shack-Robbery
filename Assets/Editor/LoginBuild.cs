using System.IO;
using System.Xml;
using UnityEditor.Build;

/// <summary>Lets links that start with snackshack-auth:// open the game on Android: signing in comes back from the browser that way.</summary>
public class LoginBuild
#if UNITY_ANDROID
    : UnityEditor.Android.IPostGenerateGradleAndroidProject
#endif
{
    private const string Android = "http://schemas.android.com/apk/res/android";

    public int callbackOrder => 10;

    public void OnPostGenerateGradleAndroidProject(string path) => Add(Path.Combine(path, "src/main/AndroidManifest.xml"));

    public static void Add(string file)
    {
        var manifest = new XmlDocument();
        manifest.Load(file);
        var names = new XmlNamespaceManager(manifest.NameTable);
        names.AddNamespace("android", Android);
        XmlNodeList screens = manifest.SelectNodes("/manifest/application/activity[intent-filter/category/@android:name='android.intent.category.LAUNCHER']", names);
        if (screens.Count == 0) throw new BuildFailedException("No start screen in " + file);
        foreach (XmlNode screen in screens)
        {
            XmlElement filter = manifest.CreateElement("intent-filter");
            void Put(string kind, string attribute, string value)
            {
                XmlElement part = manifest.CreateElement(kind);
                part.SetAttribute(attribute, Android, value);
                filter.AppendChild(part);
            }
            Put("action", "name", "android.intent.action.VIEW");
            Put("category", "name", "android.intent.category.DEFAULT");
            Put("category", "name", "android.intent.category.BROWSABLE");
            Put("data", "scheme", "snackshack-auth");
            screen.AppendChild(filter);
        }
        manifest.Save(file);
    }
}
