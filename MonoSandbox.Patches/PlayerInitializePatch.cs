using HarmonyLib;
using UnityEngine;

namespace MonoSandbox.Patches;

[HarmonyPatch(typeof(GorillaTagger), "Start")]
public class PlayerInitializePatch
{
	public static void Postfix(GorillaTagger __instance)
	{
		RefCache.LHand = ((Component)__instance.offlineVRRig.leftHandTransform.parent.Find("palm.01.L")).gameObject;
		RefCache.RHand = ((Component)__instance.offlineVRRig.rightHandTransform.parent.Find("palm.01.R")).gameObject;
	}
}
