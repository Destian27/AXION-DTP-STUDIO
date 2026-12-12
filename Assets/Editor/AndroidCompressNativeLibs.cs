#if UNITY_ANDROID
using System.IO;
using UnityEditor.Android;

/// <summary>
/// Dengan minSdk >= 23, Unity menyimpan file .so di APK tanpa kompresi (dobel untuk ARMv7 + ARM64).
/// Skrip ini mengompresnya supaya APK lebih kecil dan butuh lebih sedikit ruang saat diinstal.
/// </summary>
public class AndroidCompressNativeLibs : IPostGenerateGradleAndroidProject
{
    private const string Marker = "// dtp-compress-native-libs";

    public int callbackOrder { get { return 100; } }

    public void OnPostGenerateGradleAndroidProject(string unityLibraryPath)
    {
        string gradle = Path.Combine(unityLibraryPath, "..", "launcher", "build.gradle");
        if (!File.Exists(gradle))
        {
            UnityEngine.Debug.LogWarning("[APK] launcher/build.gradle tidak ditemukan: " + gradle);
            return;
        }
        if (File.ReadAllText(gradle).Contains(Marker)) return;
        File.AppendAllText(gradle,
            "\n" + Marker + "\nandroid {\n    packaging {\n        jniLibs {\n            useLegacyPackaging = true\n        }\n    }\n}\n");
    }
}
#endif
