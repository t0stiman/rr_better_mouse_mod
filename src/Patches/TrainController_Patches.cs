using better_mouse_mod.Extensions;
using HarmonyLib;

namespace better_mouse_mod.Patches;

[HarmonyPatch(typeof(TrainController))]
class TrainController_Patches
{
	[HarmonyPrefix]
	[HarmonyPatch(nameof(TrainController.SelectedCar), MethodType.Setter)]
	static void SelectedCar_Setter_Prefix(Model.Car value)
	{
		if (
			!ModEntryPoint.MySettings!.PlaceAvatarInChairOnSelectCar
			|| value == null
			|| value.IsInBardo
		  || !value.IsLocomotive
		)
		{
			return;
		}
		
		ModEntryPoint.Debug(nameof(SelectedCar_Setter_Prefix));
		
		CameraSelector.shared.JumpToSeatWithoutCameraChange(value);
	}
}