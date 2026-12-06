using GorillaLocomotion;
using HarmonyLib;
using UnityEngine;

namespace MonoSandbox.Patches;

[HarmonyPatch(typeof(GTPlayer), "GetSlidePercentage")]
public class PlayerSurfacePatch
{
	public static void Prefix(RaycastHit raycastHit)
	{
		MineDetonate mineDetonate = default;
		if ((bool)((Object)(object)raycastHit.collider) && ((Component)raycastHit.collider).gameObject.TryGetComponent<MineDetonate>(out mineDetonate))
		{
			mineDetonate.Explode();
		}
	}
}
