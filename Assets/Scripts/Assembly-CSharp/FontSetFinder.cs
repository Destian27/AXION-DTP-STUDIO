using System.Collections.Generic;
using UnityEngine;

internal class FontSetFinder : Singleton<FontSetFinder>
{
	private string mBasePath = string.Empty;

	private SDFTreeNode mConfig;

	// Skala font bitmap agar tinggi huruf selalu sebanding dengan desain 768 px.
	private float mScreenScale = 1f;

	public string basePath
	{
		get
		{
			return mBasePath;
		}
	}

	public FontSetFinder()
	{
		mConfig = SingletonMonoBehaviour<ResourcesManager>.instance.Open("Registry/FontsConfig");
		string text = string.Empty;
		if (text == string.Empty)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<string, string> attribute in mConfig.to("AllResolutions").attributes)
			{
				string value = attribute.Value;
				list.Add(int.Parse(value));
			}
			list.Sort();
			text = list[list.Count - 1].ToString();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] >= ScreenShortSide)
				{
					text = list[i].ToString();
					break;
				}
			}
			mScreenScale = (float)ScreenShortSide / int.Parse(text);
		}
		Debug.Log("Using font REZ: " + text.ToString());
		mBasePath = Singleton<Localizer>.instance.LocalizeFontPath("Fonts/" + text + "/");
		string fontSet = Singleton<GameVersion>.instance.fontSet;
		mConfig = mConfig.to(fontSet);
		if (mConfig != null)
		{
			mConfig = mConfig.to(text);
		}
	}

	public float GetScaleFactor(string fontName)
	{
		if (mConfig == null || !mConfig.hasChild(fontName))
		{
			return mScreenScale;
		}
		SDFTreeNode sDFTreeNode = mConfig.to(fontName);
		if (sDFTreeNode.hasAttribute("scale"))
		{
			return float.Parse(sDFTreeNode["scale"], System.Globalization.CultureInfo.InvariantCulture);
		}
		return mScreenScale;
	}

	public string GetPrefab(string fontName)
	{
		if (mConfig == null || !mConfig.hasChild(fontName))
		{
			return string.Empty;
		}
		SDFTreeNode sDFTreeNode = mConfig.to(fontName);
		if (sDFTreeNode.hasAttribute("prefab"))
		{
			return sDFTreeNode["prefab"];
		}
		return string.Empty;
	}

	private static int ScreenShortSide
	{
		get
		{
			return Mathf.Min(Screen.width, Screen.height);
		}
	}
}
