// Perbaikan tampilan Samurai vs Zombie DTP 1.
// Semua angka desimal di file layout dan registry ditulis dengan titik ("0.5", "1.2", "400.2").
// Di HP berbahasa Indonesia (dan bahasa lain yang memakai koma desimal), float.Parse("1.0")
// terbaca 10, sehingga panah tutorial, lingkaran, skala ikon, transisi, dan urutan tumpukan UI rusak.
// Script ini memaksa seluruh game membaca dan menulis angka dengan format invariant (titik)
// sebelum scene pertama dimuat, dan mengulanginya setiap kali scene dimuat.
public static class InvariantCultureFix
{
	[UnityEngine.Scripting.Preserve]
	[UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void Init()
	{
		Apply();
		UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
		UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
	}

	[UnityEngine.Scripting.Preserve]
	[UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void BeforeSceneLoad()
	{
		Apply();
	}

	private static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
	{
		Apply();
	}

	public static void Apply()
	{
		System.Globalization.CultureInfo invariantCulture = System.Globalization.CultureInfo.InvariantCulture;
		System.Globalization.CultureInfo.DefaultThreadCurrentCulture = invariantCulture;
		System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = invariantCulture;
		System.Threading.Thread.CurrentThread.CurrentCulture = invariantCulture;
		System.Threading.Thread.CurrentThread.CurrentUICulture = invariantCulture;
	}
}
