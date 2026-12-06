using HarmonyLib;
using UI;
using better_mouse_mod.Extensions;

namespace better_mouse_mod.Patches;

//TODO disabled because of crashes

// /// <summary>
// /// Cycle through your locomotives with the page up / page down keys
// /// </summary>
// [HarmonyPatch(typeof(GameInput))]
// [HarmonyPatch(nameof(GameInput.Update))]
// public class GameInput_Update_Patch
// {
	// static void Postfix()
	// {
	// static void SwitchButtonStuff()
	// {
	// 	if (!ModEntryPoint.MySettings!.SwitchCarsWithButton)
	// 	{
	// 		return;
	// 	}
	//
	// 	var delta = Convert.ToInt32(Input.GetKeyDown(KeyCode.PageUp)) - 
	// 	               Convert.ToInt32(Input.GetKeyDown(KeyCode.PageDown));
	// 	if (delta == 0)
	// 	{
	// 		return;
	// 	}
	// 	
	// 	var locomotives = TrainController.Shared.Cars.Where(car => car.IsLocomotive).ToList();
	// 	if (locomotives.Count == 0)
	// 	{
	// 		return;
	// 	}
	// 	
	// 	var selectedLocomotive = TrainController.Shared.SelectedLocomotive;
	//
	// 	int newSelectionIndex;
	// 	if (selectedLocomotive == null) // no locomotive selected
	// 	{
	// 		newSelectionIndex = 0;
	// 	}
	// 	else
	// 	{
	// 		var selectedIndex = locomotives.IndexOf(selectedLocomotive);
	// 		if (selectedIndex == -1)
	// 		{
	// 			ModEntryPoint.Error("Can't find selected locomotive in list");
	// 		}
	// 		
	// 		newSelectionIndex = Stuff.CPPModulo(selectedIndex + delta, locomotives.Count);
	// 	}
	// 	
	// 	TrainController.Shared.SelectedCar = locomotives[newSelectionIndex];
	// 	CameraSelector.shared.JumpToCar(TrainController.Shared.SelectedCar);
	// }
// }