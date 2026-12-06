using System;
using Cameras;
using Game;
using HarmonyLib;
using Helpers;
using UI;
using UnityEngine;

namespace better_mouse_mod.Patches;

/// <summary>
/// these patches are for the 3rd person / flying camera
/// </summary>
[HarmonyPatch(typeof(StrategyCameraController))]
public class StrategyCameraController_Patches
{
	/// <summary>
	/// Disable camera smoothing, third person camera mouse toggle,  
	/// </summary>
	[HarmonyPrefix]
	[HarmonyPatch(nameof(StrategyCameraController.UpdateInput))]
	private static bool UpdateInput_Prefix(ref StrategyCameraController __instance)
	{
		if (!ModEntryPoint.MySettings!.DisableCameraSmoothing && !ModEntryPoint.MySettings.ThirdPersonToggleMode)
		{
			return Constants.EXECUTE_ORIGINAL;
		}

		// ======= unchanged: ======

		// WASD and QE
		Vector3 movement =
			GameInput.Shared.GetMovement(__instance.normalSpeed, __instance.fastSpeed, __instance.fasterSpeed);
		__instance._movementInput = new Vector3(movement.x, 0.0f, movement.z);

		// this is moving the camera with Q and E
		__instance._angleYRateInput = movement.y / 5f;

		bool doPanning = false;
		bool doLookEnable = false;
		if (!GameInput.IsMouseOverUI(out _, out _))
		{
			doPanning = GameInput.Shared.PanCameraPressed;
			doLookEnable = Input.GetMouseButtonDown(1);
		}

		if (GameInput.IsMouseOverGameWindow() && Math.Abs(Input.mouseScrollDelta.y) > 1.0 / 1000.0)
		{
			__instance._distanceScrollInput -= Input.mouseScrollDelta.y;
		}

		if (doPanning)
		{
			__instance._panning = true;
			__instance._panStartMousePosition = Input.mousePosition;
			__instance._panLastMousePosition = __instance._panStartMousePosition;
			__instance._panPixelDelta = Vector2.zero;
			__instance._panDragPixels = 0.0f;
		}
		else if (__instance._panning && GameInput.Shared.PanCameraHeld)
		{
			Vector3 mousePosition = Input.mousePosition;
			Vector2 vector2 = mousePosition - __instance._panLastMousePosition;
			__instance._panLastMousePosition = mousePosition;
			__instance._panPixelDelta += vector2;
			__instance._panDragPixels = Mathf.Max(__instance._panDragPixels,
				Vector3.Distance(mousePosition, __instance._panStartMousePosition));
		}
		else
		{
			__instance._panning = false;
		}

		// ======= changed: ======

		if (doLookEnable)
		{
			if (ModEntryPoint.MySettings!.ThirdPersonToggleMode)
			{
				__instance._rotateStarted = !__instance._rotateStarted;

				if (__instance._rotateStarted)
				{
					UIStateArbiter.MouseLookActive = true;
				}
				else
				{
					UIStateArbiter.MouseLookActive = false;
				}
			}
			else
			{
				__instance._rotateStartPosition = Input.mousePosition;
				__instance._rotateStarted = true;
			}
		}

		if (__instance._rotateStarted && !ModEntryPoint.MySettings!.ThirdPersonToggleMode &&
		    !Input.GetMouseButton(Constants.RIGHT_MOUSE_BUTTON))
		{
			__instance._rotateStarted = false;
		}

		if (__instance._rotateStarted)
		{
			if (ModEntryPoint.MySettings!.DisableCameraSmoothing || ModEntryPoint.MySettings!.ThirdPersonToggleMode)
			{
				var lookInput = GameInput.Shared.LookDelta;
				//y and x intentionally reversed
				__instance._angleYDragInput = lookInput.x;
				__instance._angleXDragInput = -lookInput.y;
			}
			else
			{
				__instance._rotateCurrentPosition = Input.mousePosition;
				Vector3 vector3 = __instance._rotateStartPosition - __instance._rotateCurrentPosition;

				__instance._rotateStartPosition = __instance._rotateCurrentPosition;
				int num = Preferences.MouseLookInvert ? -1 : 1;
				__instance._angleYDragInput += (float)(-(double)vector3.x * 0.8500000238418579);
				__instance._angleXDragInput += (float)(num * (double)vector3.y * 0.5);
			}
		}

		// ======= unchanged: ======

		if (Time.timeScale <= 0.0)
		{
			__instance.ClearBankedInput();
		}

		return Constants.SKIP_ORIGINAL;
	}

	/// <summary>
	/// Disable camera smoothing  
	/// </summary>
	[HarmonyPrefix]
	[HarmonyPatch(nameof(StrategyCameraController.UpdateCameraPosition))]
	private static bool UpdateCameraPosition_Prefix(StrategyCameraController __instance, bool immediate)
	{
		if (immediate || !ModEntryPoint.MySettings!.DisableCameraSmoothing)
		{
			return Constants.EXECUTE_ORIGINAL;
		}

		// ============== unchanged: ==============

		float fixedDeltaTime = Time.fixedDeltaTime;
		__instance._targetHeight = __instance.targetHeightFree;
		Vector3 vector3_1 = __instance.distanceToSpeed.Evaluate(__instance._distance) * fixedDeltaTime *
		                    __instance._movementInput;
		float t = fixedDeltaTime * 5f;
		vector3_1.y = 0.0f;
		__instance._movementVelocity = Vector3.Lerp(__instance._movementVelocity,
			__instance.transform.rotation.OnlyEulerY() * vector3_1, t);
		__instance._targetPosition += 50f * fixedDeltaTime * __instance._movementVelocity;
		if (__instance._movementVelocity.magnitude > 1.0 / 1000.0)
			__instance._moveToTarget = null;
		if (__instance._moveToTarget.HasValue)
		{
			__instance._moveTimer += fixedDeltaTime;
			__instance._targetPosition =
				Vector3.Lerp(__instance._targetPosition, __instance._moveToTarget.Value, fixedDeltaTime * 10f);
			if (__instance._moveTimer > 5.0)
			{
				__instance._targetPosition = __instance._moveToTarget.Value;
				__instance._moveToTarget = null;
			}
		}

		Vector3 vector3_2 = __instance.ConsumePanOffset();
		bool flag = vector3_2 != Vector3.zero;
		if (flag)
		{
			__instance._targetPosition += vector3_2;
			__instance._moveToTarget = null;
			if (__instance._panDragPixels > (double)__instance.panClickSlopPixels)
				__instance.FollowCar = null;
		}

		float num = 0.0f;
		if (__instance._movementVelocity.magnitude > 1.0 / 1000.0)
		{
			__instance._targetPosition = __instance.SnapToGround(__instance._targetPosition);
			__instance.FollowCar = null;
		}
		else if (__instance.FollowCar != null)
		{
			(Vector3 position, Quaternion rotation) = __instance.FollowCar.GetMoverTargetPositionRotation();
			Vector3 vector3_3 = __instance._followInertia.Update(rotation * Vector3.forward * __instance.FollowCar.velocity,
				fixedDeltaTime, Preferences.CameraInertia);
			Vector3 vector3_4 = __instance._targetHeight * Vector3.up;
			__instance._targetPosition = position + vector3_4 + vector3_3;
			float y = (rotation * Quaternion.Inverse(__instance._followCarInitialRotation)).eulerAngles.y;
			num = Mathf.Abs(Mathf.DeltaAngle(__instance._extraRotationY, y)) < 10.0
				? Mathf.LerpAngle(__instance._extraRotationY, y, t)
				: y;
		}
		else if (flag)
			__instance._targetPosition = __instance.SnapToGround(__instance._targetPosition);

		__instance._extraRotationY = num;

		__instance._distanceVelocity = Mathf.Lerp(__instance._distanceVelocity, __instance._distanceScrollInput, t);

		// ============== changed: ==============

		// __instance.ClearBankedInput();
		__instance._distance += __instance._distanceVelocity * __instance.ZoomDelta * fixedDeltaTime;

		__instance._angleY += __instance._angleYDragInput * Preferences.MouseLookSpeed;
		__instance._angleX += __instance._angleXDragInput * Preferences.MouseLookSpeed;

		// ============== end of changed code ==============

		__instance._distance = Mathf.Clamp(__instance._distance, 1f, 500f);
		__instance._angleX = Mathf.Clamp(__instance._angleX, -30f, 90f);
		__instance.CalculatePositionRotation(out var position1, out var rotation1);
		__instance.MoveAboveGround(ref position1, ref rotation1);
		__instance.SetPositionRotation(position1, rotation1, immediate);

		return Constants.SKIP_ORIGINAL;
	}
	
	/// <summary>
	/// Disable camera smoothing
	/// </summary>
	[HarmonyPrefix]
	[HarmonyPatch(nameof(StrategyCameraController.UpdatePosition))]

	private static bool UpdatePosition_Prefix(ref StrategyCameraController __instance, bool immediate)
	{
		if (immediate || !ModEntryPoint.MySettings!.DisableCameraSmoothing)
		{
			return Constants.EXECUTE_ORIGINAL;
		}

		var rotation = Quaternion.Euler(__instance._angleX, __instance._angleY + __instance._extraRotationY, 0.0f);
		var position = __instance._targetPosition + rotation * (Vector3.back * __instance._distance);

		var transform = __instance.transform;
		transform.position = position;
		transform.rotation = rotation;

		return Constants.SKIP_ORIGINAL;
	}
}