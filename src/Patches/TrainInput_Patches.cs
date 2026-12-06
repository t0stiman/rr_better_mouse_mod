using System;
using better_mouse_mod.Extensions;
using Game.Messages;
using HarmonyLib;
using Model;
using RollingStock;
using RollingStock.Controls;
using UI;
using UI.Common;
using UnityEngine;

namespace better_mouse_mod.Patches;

/// <summary>
/// Patches for the RepeatInterval settings (reverser & throttle)
/// brakes: see GameInput_Patches
/// </summary>
[HarmonyPatch(typeof(TrainInput))]
class TrainInput_Update_Patch
{
	[HarmonyPrefix]
	[HarmonyPatch(nameof(TrainInput.Update))]
	static bool Update_Prefix(ref TrainInput __instance)
	{
		Yes(ref __instance);
		return Constants.SKIP_ORIGINAL;
	}
	
	// made this a function so i dont have to specify the bool return value everytime
	private static void Yes(ref TrainInput __instance)
	{
		if (!__instance.TryGetLocomotiveControlAdapter(out BaseLocomotive loco, out LocomotiveControlAdapter adapter))
		{
			return;
		}

		var settings = ModEntryPoint.MySettings!;

		GameInput gameInput = GameInput.Shared;
		bool isControlDown = GameInput.IsControlDown;
		bool isShiftDown = GameInput.IsShiftDown;
		
		var smoothStepSize = settings.Smooth_StepSize;
		if (isShiftDown)
		{
			smoothStepSize *= 5;
		}
		
		{
			float reverserDelta = 0.0f;
			float reverserStepSize = loco.CarType.IsLocomotiveDiesel | isControlDown ? 1f : 0.1f;
			float reverserRepeatInterval = settings.Notched_RepeatInterval_s;
			
			if (gameInput.GetReverserBack(reverserRepeatInterval))
			{
				reverserDelta = -reverserStepSize;
			}
			else if (gameInput.GetReverserForward(reverserRepeatInterval))
			{
				reverserDelta = reverserStepSize;
			}
			
			if (reverserDelta != 0.0)
				__instance.ChangeValue(PropertyChange.Control.Reverser, Mathf.Clamp(adapter.AbstractReverser + reverserDelta, -1, 1));
		}

		{
			float throttleDelta = 0.0f;

			var throttleNotches = adapter.ThrottleInputNotches;
			if (throttleNotches > 0) //notched
			{
				var throttleInput = 0;
				if (gameInput.GetThrottleDown(settings.Notched_RepeatInterval_s))
				{
					throttleInput -= 1;
				}

				if (gameInput.GetThrottleUp(settings.Notched_RepeatInterval_s))
				{
					throttleInput += 1;
				}

				if (throttleInput > 0 && adapter.AbstractThrottle < 1.0)
				{
					__instance.ChangeValue(PropertyChange.Control.Throttle,
						Mathf.Clamp01(adapter.AbstractThrottle + 1f / throttleNotches));
				}

				if (throttleInput < 0 && adapter.AbstractThrottle > 0.0)
				{
					__instance.ChangeValue(PropertyChange.Control.Throttle,
						Mathf.Clamp01(adapter.AbstractThrottle - 1f / throttleNotches));
				}
			}
			else
			{
				//not notched (steam)
				if (gameInput.ThrottleDownRepeating)
				{
					throttleDelta = -smoothStepSize;
				}
				else if (gameInput.ThrottleUpRepeating)
				{
					throttleDelta = smoothStepSize;
				}
			}
			
			if (throttleDelta != 0.0)
				__instance.ChangeValue(PropertyChange.Control.Throttle, Mathf.Clamp01(adapter.AbstractThrottle + throttleDelta));
		}
		
		{
			float trainBrakeDelta = 0;

			if (gameInput.TrainBrakeRelease)
				trainBrakeDelta -= smoothStepSize;
			else if (gameInput.TrainBrakeApply)
				trainBrakeDelta += smoothStepSize;
			
			if (trainBrakeDelta != 0.0)
				__instance.ChangeValue(PropertyChange.Control.TrainBrake, Mathf.Clamp(adapter.TrainBrakeSetting + trainBrakeDelta, 0.0f, 1f));
		}

		{
			float locomotiveBrakeDelta = 0;
			if (gameInput.LocomotiveBrakeRelease)
				locomotiveBrakeDelta -= smoothStepSize;
			if (gameInput.LocomotiveBrakeApply)
				locomotiveBrakeDelta += smoothStepSize;
			
			if (gameInput.LocomotiveBrakeReleaseUp && adapter.LocomotiveBrakeSetting < 0.0)
				__instance.ChangeValue(PropertyChange.Control.LocomotiveBrake, 0.0f);
			
			if (locomotiveBrakeDelta != 0.0)
			{
				double locomotiveBrakeSetting = adapter.LocomotiveBrakeSetting;
				float num9 = Mathf.Clamp((float) locomotiveBrakeSetting + locomotiveBrakeDelta, -0.1f, 1f);
				if (locomotiveBrakeSetting <= 0.0 && locomotiveBrakeDelta < 0.0)
					num9 = -0.1f;
				__instance.ChangeValue(PropertyChange.Control.LocomotiveBrake, num9);
			}
		}
    
    if (gameInput.Bell)
      loco.ControlProperties[PropertyChange.Control.Bell] = !loco.ControlProperties[PropertyChange.Control.Bell];
    
    if (gameInput.CylinderCock)
      loco.ControlProperties[PropertyChange.Control.CylinderCock] = !loco.ControlProperties[PropertyChange.Control.CylinderCock];

    {
	    float hornInput = gameInput.InputHorn;
	    
	    if (gameInput.HornExpressionEnabledThisFrame)
		    __instance._hornDownMousePosition = gameInput.HornExpressionValue;
	    if (gameInput.HornExpressionEnabled)
	    {
		    __instance._hornDownMousePosition += gameInput.HornExpressionValue;
		    hornInput = Mathf.Clamp01((float) (-(double) __instance._hornDownMousePosition / 200.0));
	    }
	    if (((Math.Abs(hornInput - __instance._hornWas) > 0.009999999776482582 ? 1 : 0) | (hornInput != 0.0 ? 0 : __instance._hornWas != 0.0 ? 1 : 0)) != 0)
	    {
		    loco.ControlProperties[PropertyChange.Control.Horn] = hornInput;
		    __instance._hornWas = hornInput;
	    }
    }

    {
	    int inputHeadlight = gameInput.InputHeadlight;
	    if (inputHeadlight == 0)
		    return;
	    Toast.Present(
		    "Headlight: " +
		    HeadlightToggleLogic.TextForState(
			    HeadlightToggleLogic.SetHeadlightStateOffset(loco.KeyValueObject, inputHeadlight)), ToastPosition.Bottom);
    }
	}
}