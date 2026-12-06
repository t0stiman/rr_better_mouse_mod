using RailroaderModSettings;

namespace better_mouse_mod;

public sealed class Settings
{
	//General
	[ModSetting("Disable camera smoothing, makes the controls much more direct")]
	public bool DisableCameraSmoothing = true;
	
	[ModSetting("Toggle 3rd person camera movement with right click instead of holding")]
	public bool ThirdPersonToggleMode = true;
	
	[ModSetting("Flip switches from further away when you zoom in with your camera")]
	public bool ZoomDependentSwitchRange = true;
	
	[ModSetting("When you select a locomotive, place your avatar in an unoccupied seat in the locomotive")]
	public bool PlaceAvatarInChairOnSelectCar = true;

	//Vehicle controls
	private const string vehicle_controls = "Vehicle Controls";
	
	//TODO missing in settings menu
	
	// How fast vehicle control inputs should be repeated when holding the button (in milliseconds)
	[ModSetting(
		"Repeat interval for notched controls in milliseconds. Recommended: 150",
		Section = vehicle_controls,
		Min = 10,
		Max = 1000,
		Precision = 0,
		Step = 10
	)]
	public int Notched_RepeatInterval_ms = 150;
	
	public float Notched_RepeatInterval_s => Notched_RepeatInterval_ms / 1000f;
	
	[ModSetting(
		"Step size for smooth controls. Smaller step = slower changing. Recommended: 0.05",
		Section = vehicle_controls
	)]
	public float Smooth_StepSize = 0.05f;
	
	//TODO temporarily disabled because it makes the game crash sometimes
	// [ModSetting("Select the next locomotive with PAGE DOWN, previous with PAGE UP", Section = loc_switching)]
	// public bool SwitchCarsWithButton = true;

	//logging stuff
	private const string logging = "Logging";
	
	[ModSetting("Log messages to the in-game console as well as Player.log", Section = logging)]
	public bool LogToConsole = false;
	
	[ModSetting("Enable debug messages", Section = logging)]
	public bool EnableDebugLogs = false;
}
