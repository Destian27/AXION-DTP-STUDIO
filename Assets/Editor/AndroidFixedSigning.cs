using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

/// <summary>
/// Pakai keystore yang sama di setiap build (termasuk Unity Cloud), supaya APK baru bisa menimpa APK lama.
/// Kalau keystore sudah diatur sendiri (dashboard / CIBuild), pengaturan itu yang dipakai.
/// </summary>
public class AndroidFixedSigning : IPreprocessBuildWithReport
{
    public int callbackOrder { get { return 0; } }

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android) return;
        if (PlayerSettings.Android.useCustomKeystore) return;

        const string keystore = "Keystore/dtp.keystore";
        if (!File.Exists(keystore)) return;

        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = Path.GetFullPath(keystore);
        PlayerSettings.Android.keystorePass = "dtp123456";
        PlayerSettings.Android.keyaliasName = "dtpkey";
        PlayerSettings.Android.keyaliasPass = "dtp123456";
    }
}
