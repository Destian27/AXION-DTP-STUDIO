using UnityEngine;

// Pengganti ParticleRenderer lama (komponen itu sudah dihapus dari Unity sejak 2018).
// Menyimpan pengaturan renderer lama dan menerapkannya ke ParticleSystemRenderer yang dibuat oleh
// LegacyParticleEmitter pada GameObject yang sama.
public class LegacyParticleRenderer : MonoBehaviour
{
	public bool visible = true;

	[SerializeField]
	private Material m_Material;

	// 0 = Billboard, 1 = Stretched, 2 = SortedBillboard, 3 = VerticalBillboard, 4 = HorizontalBillboard
	public int stretchMode;

	public float lengthScale = 1f;

	public float velocityScale;

	public float cameraVelocityScale;

	public float maxParticleSize = 0.25f;

	public int uvTilesX = 1;

	public int uvTilesY = 1;

	public float uvCycles = 1f;

	// ParticleRenderer lama turunan Renderer sehingga punya `material`; ChangeMaterial.cs masih memakainya.
	public Material material
	{
		get
		{
			return m_Material;
		}
		set
		{
			m_Material = value;
			Refresh();
		}
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void OnDisable()
	{
		Refresh();
	}

	public void Refresh()
	{
		ParticleSystemRenderer component = GetComponent<ParticleSystemRenderer>();
		if (component != null)
		{
			ApplyTo(component);
		}
	}

	public void ApplyTo(ParticleSystemRenderer target)
	{
		if (target == null)
		{
			return;
		}
		if (m_Material != null)
		{
			target.sharedMaterial = m_Material;
		}
		switch (stretchMode)
		{
		case 1:
			target.renderMode = ParticleSystemRenderMode.Stretch;
			target.lengthScale = lengthScale;
			target.velocityScale = velocityScale;
			target.cameraVelocityScale = cameraVelocityScale;
			break;
		case 3:
			target.renderMode = ParticleSystemRenderMode.VerticalBillboard;
			break;
		case 4:
			target.renderMode = ParticleSystemRenderMode.HorizontalBillboard;
			break;
		default:
			target.renderMode = ParticleSystemRenderMode.Billboard;
			break;
		}
		target.maxParticleSize = Mathf.Clamp(maxParticleSize, 0f, 1000f);
		target.enabled = enabled && visible;
	}
}
