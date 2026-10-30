using HarmonyLib;
using RollingStock;
using UnityEngine;

namespace better_mouse_mod.Patches;

// these patches are for changing the amount of notches on locomotive controls

[HarmonyPatch(typeof(DieselLocomotiveControl), nameof(DieselLocomotiveControl.ThrottleInputNotches), MethodType.Getter)]
public class DieselLocomotiveControl_ThrottleInputNotches_Patch
{
	private static bool Prefix(ref int __result)
	{
		if (!ModEntryPoint.MySettings!.ChangeThrottleNotchCount_Diesel)
		{
			return Constants.EXECUTE_ORIGINAL;
		}
		
		__result = ModEntryPoint.MySettings!.ThrottleNotchCount_Diesel;
		return Constants.SKIP_ORIGINAL;
	}
}

[HarmonyPatch(typeof(DieselLocomotiveControl), nameof(DieselLocomotiveControl.ThrottleValueSteps), MethodType.Getter)]
public class DieselLocomotiveControl_ThrottleValueSteps_Patch
{
	private static bool Prefix(ref int __result)
	{
		if (!ModEntryPoint.MySettings!.ChangeThrottleNotchCount_Diesel)
		{
			return Constants.EXECUTE_ORIGINAL;
		}
		
		__result = ModEntryPoint.MySettings!.ThrottleNotchCount_Diesel;
		return Constants.SKIP_ORIGINAL;
	}
}

[HarmonyPatch(typeof(DieselLocomotiveControl), nameof(DieselLocomotiveControl.AbstractThrottle), MethodType.Getter)]
public class DieselLocomotiveControl_AbstractThrottle_Getter_Patch
{
	private static bool Prefix(ref float __result, DieselLocomotiveControl __instance)
	{
		if (!ModEntryPoint.MySettings!.ChangeThrottleNotchCount_Diesel)
		{
			return Constants.EXECUTE_ORIGINAL;
		}
		
		__result = (float) __instance.primeMover.Notch / __instance.ThrottleInputNotches;
		return Constants.SKIP_ORIGINAL;
	}
}

[HarmonyPatch(typeof(DieselLocomotiveControl), nameof(DieselLocomotiveControl.AbstractThrottle), MethodType.Setter)]
public class DieselLocomotiveControl_AbstractThrottle_Setter_Patch
{
	private static bool Prefix(DieselLocomotiveControl __instance, float value)
	{
		if (!ModEntryPoint.MySettings!.ChangeThrottleNotchCount_Diesel)
		{
			return Constants.EXECUTE_ORIGINAL;
		}

		int notch = Mathf.RoundToInt(value * __instance.ThrottleInputNotches);
		__instance.primeMover.Notch = notch;
		if (__instance.audio != null && __instance.audio.primeMover != null)
		{
			__instance.audio.primeMover.Notch = notch;
		}
		
		return Constants.SKIP_ORIGINAL;
	}
}