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

	//Vehicle controls
	private const string vehicle_controls = "Vehicle Controls";
	
	//TODO missing in settings menu
	
	// How fast vehicle control inputs should be repeated when holding the button (in milliseconds)
	[ModSetting(
		"Repeat interval for notched controls in millisecconds (recommended: 100)",
		Section = vehicle_controls,
		Min = 10,
		Max = 1000,
		// Precision = 0,
		Step = 10
	)]
	public int Notched_RepeatInterval_ms = 100;
	
	public float Notched_RepeatInterval_s => Notched_RepeatInterval_ms / 1000f;

	[ModSetting("Change the amount of throttle notches on diesel locomotives", Section = vehicle_controls)]
	public bool ChangeThrottleNotchCount_Diesel = false;
	[ModSetting("Diesel throttle notches", Section = vehicle_controls)]
	public int ThrottleNotchCount_Diesel = 8;

	//Locomotive switching
	private const string loc_switching = "Locomotive switching";
	
	[ModSetting("When you select a locomotive, place your avatar in an unoccupied seat in the locomotive", Section = loc_switching)]
	public bool PlaceAvatarInChairOnSelectCar = true;
	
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
