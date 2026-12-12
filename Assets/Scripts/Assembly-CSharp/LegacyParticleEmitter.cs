using UnityEngine;

// Pengganti EllipsoidParticleEmitter + ParticleAnimator lama (komponen itu sudah dihapus dari Unity sejak 2018).
// Scene dan prefab lama dikonversi otomatis menjadi komponen ini beserta nilai aslinya. Saat Awake, komponen ini
// membuat ParticleSystem modern dengan pengaturan yang setara (bentuk elipsoid, kecepatan, warna, ukuran, flipbook, dll).
// API lama yang masih dipakai skrip game (emit, particleCount, minSize, maxSize, particles, Simulate) tetap tersedia.
public class LegacyParticleEmitter : MonoBehaviour
{
	[SerializeField]
	private bool m_Emit = true;

	public float minSize = 0.1f;

	public float maxSize = 0.1f;

	public float minEnergy = 3f;

	public float maxEnergy = 3f;

	public float minEmission = 50f;

	public float maxEmission = 50f;

	public Vector3 worldVelocity;

	public Vector3 localVelocity;

	public Vector3 rndVelocity;

	public float emitterVelocityScale = 0.05f;

	public Vector3 tangentVelocity;

	public float angularVelocity;

	public float rndAngularVelocity;

	public bool rndRotation;

	public bool simulateInWorldSpace = true;

	public bool oneShot;

	public Vector3 ellipsoid = Vector3.one;

	public float minEmitterRange;

	// Bagian dari ParticleAnimator lama.
	public bool animateColor;

	public Color[] colorAnimation;

	public Vector3 worldRotationAxis;

	public Vector3 localRotationAxis;

	public float sizeGrow;

	public Vector3 rndForce;

	public Vector3 force;

	public float damping = 1f;

	public bool autodestruct;

	// Daftar partikel per-partikel milik sistem lama; tidak lagi disimulasikan (dipakai Par*Behavior yang sudah tidak terpasang).
	[System.NonSerialized]
	public LegacyParticle[] particles = new LegacyParticle[0];

	private ParticleSystem mSystem;

	private bool mBuilt;

	public bool emit
	{
		get
		{
			return m_Emit;
		}
		set
		{
			m_Emit = value;
			ApplyEmit();
		}
	}

	public int particleCount
	{
		get
		{
			return (mSystem != null) ? mSystem.particleCount : 0;
		}
	}

	public void Simulate(float deltaTime)
	{
	}

	private void Awake()
	{
		Build();
	}

	private void OnEnable()
	{
		ApplyEmit();
	}

	private void OnDisable()
	{
		ApplyEmit();
	}

	private void ApplyEmit()
	{
		if (mSystem == null)
		{
			return;
		}
		bool flag = m_Emit && enabled;
		ParticleSystem.EmissionModule emission = mSystem.emission;
		bool wasOn = emission.enabled;
		emission.enabled = flag;
		if (flag && !wasOn && oneShot && mSystem.isStopped)
		{
			mSystem.Play(true);
		}
	}

	private bool HasVolume()
	{
		return ellipsoid.x > 0.0001f || ellipsoid.y > 0.0001f || ellipsoid.z > 0.0001f;
	}

	private void Build()
	{
		if (mBuilt)
		{
			return;
		}
		mBuilt = true;
		try
		{
			ParticleSystem system = GetComponent<ParticleSystem>();
			if (system == null)
			{
				system = gameObject.AddComponent<ParticleSystem>();
			}
			system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			ConfigureMain(system);
			ConfigureEmission(system);
			ConfigureShape(system);
			ConfigureMotion(system);
			ConfigureAppearance(system);
			LegacyParticleRenderer legacyRenderer = GetComponent<LegacyParticleRenderer>();
			if (legacyRenderer != null)
			{
				legacyRenderer.ApplyTo(system.GetComponent<ParticleSystemRenderer>());
				ConfigureSheet(system, legacyRenderer);
			}
			mSystem = system;
			system.Play(true);
		}
		catch (System.Exception ex)
		{
			UnityEngine.Debug.LogWarning("LegacyParticleEmitter: gagal membuat ParticleSystem pada '" + name + "': " + ex.Message);
		}
	}

	private void ConfigureMain(ParticleSystem system)
	{
		float lifeMin = Mathf.Max(minEnergy, 0.01f);
		float lifeMax = Mathf.Max(maxEnergy, lifeMin);
		float sizeMin = Mathf.Max(minSize, 0f);
		float sizeMax = Mathf.Max(maxSize, sizeMin);
		float rateMax = Mathf.Max(minEmission, maxEmission);
		ParticleSystem.MainModule main = system.main;
		main.loop = !oneShot;
		main.duration = oneShot ? 0.1f : 5f;
		main.playOnAwake = true;
		main.prewarm = false;
		main.simulationSpace = simulateInWorldSpace ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
		main.scalingMode = ParticleSystemScalingMode.Shape;
		main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
		main.startSpeed = 0f;
		main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
		main.startColor = Color.white;
		if (rndRotation)
		{
			main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.2831855f);
		}
		else
		{
			main.startRotation = 0f;
		}
		main.maxParticles = Mathf.Clamp(Mathf.CeilToInt(rateMax * lifeMax * 1.25f) + 8, 8, 20000);
		main.stopAction = autodestruct ? ParticleSystemStopAction.Destroy : ParticleSystemStopAction.None;
	}

	private void ConfigureEmission(ParticleSystem system)
	{
		ParticleSystem.EmissionModule emission = system.emission;
		if (oneShot)
		{
			emission.rateOverTime = 0f;
			short low = (short)Mathf.Clamp(Mathf.RoundToInt(minEmission), 0, 30000);
			short high = (short)Mathf.Clamp(Mathf.RoundToInt(maxEmission), 0, 30000);
			if (high < low)
			{
				high = low;
			}
			emission.SetBursts(new ParticleSystem.Burst[1] { new ParticleSystem.Burst(0f, low, high) });
		}
		else
		{
			emission.rateOverTime = new ParticleSystem.MinMaxCurve(Mathf.Max(minEmission, 0f), Mathf.Max(maxEmission, minEmission));
		}
		emission.enabled = m_Emit && enabled;
	}

	private void ConfigureShape(ParticleSystem system)
	{
		ParticleSystem.ShapeModule shape = system.shape;
		if (!HasVolume())
		{
			shape.enabled = false;
			return;
		}
		float maxRadius = Mathf.Max(ellipsoid.x, Mathf.Max(ellipsoid.y, ellipsoid.z));
		float thickness = 1f;
		if (minEmitterRange > 0f && maxRadius > 0.0001f)
		{
			thickness = Mathf.Clamp01(1f - minEmitterRange / maxRadius);
		}
		shape.enabled = true;
		shape.shapeType = ParticleSystemShapeType.Sphere;
		shape.radius = 1f;
		shape.scale = ellipsoid;
		shape.radiusThickness = thickness;
	}

	private void ConfigureMotion(ParticleSystem system)
	{
		bool worldUsed = worldVelocity.sqrMagnitude > 0f || worldRotationAxis.sqrMagnitude > 0f;
		bool localUsed = localVelocity.sqrMagnitude > 0f || localRotationAxis.sqrMagnitude > 0f;
		bool useLocal = localUsed && !worldUsed;
		Vector3 tangent = Vector3.zero;
		if (HasVolume() && tangentVelocity.sqrMagnitude > 0f)
		{
			float radius = Mathf.Max((ellipsoid.x + ellipsoid.y + ellipsoid.z) / 3f, 0.01f);
			tangent = tangentVelocity / radius;
		}
		Vector3 velocity;
		Vector3 orbit;
		if (useLocal)
		{
			velocity = localVelocity;
			orbit = localRotationAxis + tangent;
		}
		else
		{
			velocity = worldVelocity + transform.TransformDirection(localVelocity);
			orbit = worldRotationAxis + transform.TransformDirection(localRotationAxis + tangent);
		}
		Vector3 random = rndVelocity;
		if (damping <= 0.0001f)
		{
			// damping 0 pada sistem lama = kecepatan awal langsung hilang.
			velocity = Vector3.zero;
			random = Vector3.zero;
		}
		float limit = 12.566371f;
		orbit.x = Mathf.Clamp(orbit.x, -limit, limit);
		orbit.y = Mathf.Clamp(orbit.y, -limit, limit);
		orbit.z = Mathf.Clamp(orbit.z, -limit, limit);
		bool needVelocity = velocity.sqrMagnitude > 0f || random.sqrMagnitude > 0f || orbit.sqrMagnitude > 0f;
		ParticleSystem.VelocityOverLifetimeModule velocityModule = system.velocityOverLifetime;
		velocityModule.enabled = needVelocity;
		if (needVelocity)
		{
			velocityModule.space = useLocal ? ParticleSystemSimulationSpace.Local : ParticleSystemSimulationSpace.World;
			velocityModule.x = new ParticleSystem.MinMaxCurve(velocity.x - random.x, velocity.x + random.x);
			velocityModule.y = new ParticleSystem.MinMaxCurve(velocity.y - random.y, velocity.y + random.y);
			velocityModule.z = new ParticleSystem.MinMaxCurve(velocity.z - random.z, velocity.z + random.z);
			velocityModule.orbitalX = new ParticleSystem.MinMaxCurve(orbit.x, orbit.x);
			velocityModule.orbitalY = new ParticleSystem.MinMaxCurve(orbit.y, orbit.y);
			velocityModule.orbitalZ = new ParticleSystem.MinMaxCurve(orbit.z, orbit.z);
		}
		bool needForce = force.sqrMagnitude > 0f || rndForce.sqrMagnitude > 0f;
		ParticleSystem.ForceOverLifetimeModule forceModule = system.forceOverLifetime;
		forceModule.enabled = needForce;
		if (needForce)
		{
			forceModule.space = ParticleSystemSimulationSpace.World;
			forceModule.x = new ParticleSystem.MinMaxCurve(force.x - rndForce.x, force.x + rndForce.x);
			forceModule.y = new ParticleSystem.MinMaxCurve(force.y - rndForce.y, force.y + rndForce.y);
			forceModule.z = new ParticleSystem.MinMaxCurve(force.z - rndForce.z, force.z + rndForce.z);
		}
		if (damping > 0.0001f && damping < 0.999f)
		{
			// Peredaman eksponensial: kecepatan dikali damping setiap detik.
			ParticleSystem.LimitVelocityOverLifetimeModule limitModule = system.limitVelocityOverLifetime;
			limitModule.enabled = true;
			limitModule.limit = new ParticleSystem.MinMaxCurve(100000f);
			limitModule.dampen = 0f;
			limitModule.drag = new ParticleSystem.MinMaxCurve(-Mathf.Log(damping));
			limitModule.multiplyDragByParticleSize = false;
			limitModule.multiplyDragByParticleVelocity = false;
		}
	}

	private void ConfigureAppearance(ParticleSystem system)
	{
		if (animateColor && colorAnimation != null && colorAnimation.Length >= 2)
		{
			int count = Mathf.Min(colorAnimation.Length, 8);
			GradientColorKey[] colorKeys = new GradientColorKey[count];
			GradientAlphaKey[] alphaKeys = new GradientAlphaKey[count];
			for (int i = 0; i < count; i++)
			{
				float keyTime = (float)i / (float)(count - 1);
				Color keyColor = colorAnimation[i];
				colorKeys[i] = new GradientColorKey(new Color(keyColor.r, keyColor.g, keyColor.b, 1f), keyTime);
				alphaKeys[i] = new GradientAlphaKey(keyColor.a, keyTime);
			}
			Gradient gradient = new Gradient();
			gradient.SetKeys(colorKeys, alphaKeys);
			ParticleSystem.ColorOverLifetimeModule colorModule = system.colorOverLifetime;
			colorModule.enabled = true;
			colorModule.color = new ParticleSystem.MinMaxGradient(gradient);
		}
		if (Mathf.Abs(sizeGrow) > 0.0001f)
		{
			// sizeGrow lama = penambahan ukuran per detik; diubah menjadi kurva skala dari 1 ke ukuran akhir rata-rata.
			float startSize = Mathf.Max((minSize + maxSize) * 0.5f, 0.0001f);
			float lifetime = (minEnergy + maxEnergy) * 0.5f;
			float endScale = Mathf.Max(0f, (startSize + sizeGrow * lifetime) / startSize);
			ParticleSystem.SizeOverLifetimeModule sizeModule = system.sizeOverLifetime;
			sizeModule.enabled = true;
			sizeModule.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, endScale));
		}
		if (Mathf.Abs(angularVelocity) > 0.0001f || Mathf.Abs(rndAngularVelocity) > 0.0001f)
		{
			ParticleSystem.RotationOverLifetimeModule rotationModule = system.rotationOverLifetime;
			rotationModule.enabled = true;
			rotationModule.z = new ParticleSystem.MinMaxCurve((angularVelocity - rndAngularVelocity) * Mathf.Deg2Rad, (angularVelocity + rndAngularVelocity) * Mathf.Deg2Rad);
		}
	}

	private void ConfigureSheet(ParticleSystem system, LegacyParticleRenderer legacyRenderer)
	{
		int tilesX = Mathf.Max(1, legacyRenderer.uvTilesX);
		int tilesY = Mathf.Max(1, legacyRenderer.uvTilesY);
		if (tilesX * tilesY <= 1)
		{
			return;
		}
		ParticleSystem.TextureSheetAnimationModule sheet = system.textureSheetAnimation;
		sheet.enabled = true;
		sheet.numTilesX = tilesX;
		sheet.numTilesY = tilesY;
		sheet.animation = ParticleSystemAnimationType.WholeSheet;
		sheet.cycleCount = Mathf.Max(1, Mathf.RoundToInt(legacyRenderer.uvCycles));
		sheet.frameOverTime = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0f, 1f, 1f));
	}
}
