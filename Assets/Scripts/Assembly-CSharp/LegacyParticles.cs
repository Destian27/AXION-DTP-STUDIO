using UnityEngine;

public struct LegacyParticle
{
	public Vector3 position;

	public Vector3 velocity;

	public Color color;

	public float size;

	public float energy;

	public float startEnergy;
}

public class LegacyParticleEmitter : MonoBehaviour
{
	public bool emit;

	public float minSize;

	public float maxSize;

	public LegacyParticle[] particles = new LegacyParticle[0];

	public int particleCount
	{
		get
		{
			return particles.Length;
		}
	}

	public void Simulate(float deltaTime)
	{
	}
}

public class LegacyParticleRenderer : MonoBehaviour
{
	public bool visible = true;

	// ParticleRenderer lama turunan Renderer sehingga punya `material`; ChangeMaterial.cs masih memakainya.
	public Material material;
}
