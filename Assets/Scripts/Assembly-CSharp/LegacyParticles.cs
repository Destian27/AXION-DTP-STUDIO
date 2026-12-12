using UnityEngine;

// Struktur partikel lama (ParticleEmitter.particles). Dipertahankan supaya skrip lama (Par*Behavior) tetap bisa dikompilasi.
// Komponen pengganti emitter dan renderer ada di LegacyParticleEmitter.cs dan LegacyParticleRenderer.cs
// (Unity hanya bisa memasang MonoBehaviour dari file yang namanya sama dengan nama kelas).
public struct LegacyParticle
{
	public Vector3 position;

	public Vector3 velocity;

	public Color color;

	public float size;

	public float energy;

	public float startEnergy;
}
