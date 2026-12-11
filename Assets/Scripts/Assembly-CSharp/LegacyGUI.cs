using System.Collections.Generic;
using UnityEngine;

public abstract class LegacyGUIElement : MonoBehaviour
{
	private static readonly List<LegacyGUIElement> sElements = new List<LegacyGUIElement>();

	private static int sNextOrder;

	private int mOrder;

	public static List<LegacyGUIElement> Elements
	{
		get
		{
			return sElements;
		}
	}

	protected virtual void OnEnable()
	{
		mOrder = sNextOrder++;
		sElements.Add(this);
		LegacyGUIRenderer.Ensure();
	}

	protected virtual void OnDisable()
	{
		sElements.Remove(this);
	}

	public static int Compare(LegacyGUIElement a, LegacyGUIElement b)
	{
		int num = a.transform.position.z.CompareTo(b.transform.position.z);
		return (num != 0) ? num : a.mOrder.CompareTo(b.mOrder);
	}

	public abstract void Draw();

	public abstract Rect GetScreenRect();
}

public class LegacyGUIRenderer : MonoBehaviour
{
	private static LegacyGUIRenderer sInstance;

	private readonly List<LegacyGUIElement> mSorted = new List<LegacyGUIElement>();

	public static void Ensure()
	{
		if (sInstance == null && Application.isPlaying)
		{
			GameObject gameObject = new GameObject("LegacyGUIRenderer");
			DontDestroyOnLoad(gameObject);
			sInstance = gameObject.AddComponent<LegacyGUIRenderer>();
		}
	}

	private void OnGUI()
	{
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		mSorted.Clear();
		mSorted.AddRange(LegacyGUIElement.Elements);
		mSorted.Sort(LegacyGUIElement.Compare);
		for (int i = 0; i < mSorted.Count; i++)
		{
			if (mSorted[i] != null)
			{
				mSorted[i].Draw();
			}
		}
	}
}

public class LegacyGUITexture : LegacyGUIElement
{
	public Texture texture;

	public Color color = new Color(0.5f, 0.5f, 0.5f, 0.5f);

	public Rect pixelInset;

	public override Rect GetScreenRect()
	{
		Vector3 position = transform.position;
		Vector3 localScale = transform.localScale;
		float num = localScale.x * Screen.width;
		float num2 = localScale.y * Screen.height;
		return new Rect(position.x * Screen.width - num / 2f + pixelInset.x, position.y * Screen.height - num2 / 2f + pixelInset.y, num + pixelInset.width, num2 + pixelInset.height);
	}

	public override void Draw()
	{
		if (texture == null)
		{
			return;
		}
		Rect screenRect = GetScreenRect();
		Rect position = new Rect(screenRect.x, Screen.height - screenRect.y - screenRect.height, screenRect.width, screenRect.height);
		Graphics.DrawTexture(position, texture, new Rect(0f, 0f, 1f, 1f), 0, 0, 0, 0, color);
	}
}

public class LegacyGUIText : LegacyGUIElement
{
	public string text = string.Empty;

	public Font font;

	public Vector2 pixelOffset;

	public TextAnchor anchor = TextAnchor.UpperLeft;

	public TextAlignment alignment = TextAlignment.Left;

	public float fontScale = 1f;

	private Material mMaterial;

	private Font mMaterialFont;

	public Material material
	{
		get
		{
			if (font != null && font != mMaterialFont)
			{
				Color color = (mMaterial != null) ? mMaterial.color : Color.white;
				if (mMaterial != null)
				{
					Destroy(mMaterial);
				}
				mMaterial = new Material(font.material);
				mMaterial.color = color;
				mMaterialFont = font;
			}
			if (mMaterial == null)
			{
				mMaterial = new Material(Shader.Find("GUI/Text Shader"));
			}
			return mMaterial;
		}
	}

	private void OnDestroy()
	{
		if (mMaterial != null)
		{
			Destroy(mMaterial);
		}
	}

	private string[] Lines()
	{
		return (text ?? string.Empty).TrimEnd('\n').Split('\n');
	}

	private float LineWidth(string line)
	{
		float num = 0f;
		CharacterInfo info;
		foreach (char c in line)
		{
			if (font.GetCharacterInfo(c, out info))
			{
				num += info.advance;
			}
		}
		return num * fontScale;
	}

	private void Prepare()
	{
		if (font.dynamic)
		{
			font.RequestCharactersInTexture(text);
		}
	}

	public override Rect GetScreenRect()
	{
		if (font == null)
		{
			return default(Rect);
		}
		Prepare();
		string[] array = Lines();
		float num = 0f;
		for (int i = 0; i < array.Length; i++)
		{
			num = Mathf.Max(num, LineWidth(array[i]));
		}
		float num2 = array.Length * font.lineHeight * fontScale;
		int num3 = (int)anchor;
		Vector3 position = transform.position;
		float x = position.x * Screen.width + pixelOffset.x - num * (num3 % 3) * 0.5f;
		float y = position.y * Screen.height + pixelOffset.y - num2 + num2 * (num3 / 3) * 0.5f;
		return new Rect(x, y, num, num2);
	}

	public override void Draw()
	{
		if (font == null || string.IsNullOrEmpty(text) || !material.SetPass(0))
		{
			return;
		}
		Rect screenRect = GetScreenRect();
		string[] array = Lines();
		GL.PushMatrix();
		GL.LoadPixelMatrix(0f, Screen.width, 0f, Screen.height);
		GL.Begin(GL.QUADS);
		GL.Color(Color.white);
		CharacterInfo info;
		for (int i = 0; i < array.Length; i++)
		{
			float num = screenRect.x + (screenRect.width - LineWidth(array[i])) * (int)alignment * 0.5f;
			float num2 = screenRect.yMax - i * font.lineHeight * fontScale;
			foreach (char c in array[i])
			{
				if (!font.GetCharacterInfo(c, out info))
				{
					continue;
				}
				float x = num + info.minX * fontScale;
				float x2 = num + info.maxX * fontScale;
				float y = num2 + info.minY * fontScale;
				float y2 = num2 + info.maxY * fontScale;
				GL.TexCoord(info.uvBottomLeft);
				GL.Vertex3(x, y, 0f);
				GL.TexCoord(info.uvTopLeft);
				GL.Vertex3(x, y2, 0f);
				GL.TexCoord(info.uvTopRight);
				GL.Vertex3(x2, y2, 0f);
				GL.TexCoord(info.uvBottomRight);
				GL.Vertex3(x2, y, 0f);
				num += info.advance * fontScale;
			}
		}
		GL.End();
		GL.PopMatrix();
	}
}
