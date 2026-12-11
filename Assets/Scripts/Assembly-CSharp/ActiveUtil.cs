using UnityEngine;

public static class ActiveUtil
{
	public static void SetRecursively(GameObject target, bool state)
	{
		Transform[] componentsInChildren = target.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren)
		{
			transform.gameObject.SetActive(state);
		}
	}
}
