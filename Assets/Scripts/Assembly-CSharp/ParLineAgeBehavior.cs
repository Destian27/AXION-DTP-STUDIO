using System.Collections.Generic;
using UnityEngine;

public class ParLineAgeBehavior : MonoBehaviour
{
	private int x;

	private void Start()
	{
	}

	private void Update()
	{
		if (base.GetComponent<LegacyParticleEmitter>() == null)
		{
			return;
		}
		LegacyParticle[] particles = base.GetComponent<LegacyParticleEmitter>().particles;
		List<LegacyParticle> list = new List<LegacyParticle>();
		list.AddRange(particles);
		list.Sort((LegacyParticle thing1, LegacyParticle thing2) => thing1.energy.CompareTo(thing2.energy));
		LineRenderer component = GetComponent<LineRenderer>();
		component.positionCount = particles.Length;
		x = 0;
		foreach (LegacyParticle item in list)
		{
			component.SetPosition(x, item.position);
			x++;
		}
	}
}
