using RailroaderModSettings;

namespace better_mouse_mod;

public sealed class Settings
{
	//Camera
	private const string camera = "Camera";
	
	[ModSetting("Toggle 3rd person camera movement with right click instead of holding", Section = camera)]
	public bool ThirdPersonToggleMode = true;
	
	[ModSetting("Disable camera smoothing, makes the controls much more direct", Section = camera)]
	public bool DisableCameraSmoothing = true;

	//Vehicle controls
	private const string vehicle_controls = "Vehicle Controls";
	
	// How fast vehicle control inputs should be repeated when holding the button (in seconds)
	[ModSetting(
		"Repeat interval for notched controls (recommended: 0.1)", 
		Section = vehicle_controls, 
		Min = 0, 
		Max = 1, 
		Precision = 2,
		Step = 0.01
	)]
	public float Notched_RepeatInterval = 0.1f;
	
	[ModSetting("Repeat interval for smooth (non-notched) controls (recommended: 0.01)", Section = vehicle_controls)]
	public float Smooth_RepeatInterval = 0.01f; //0.05 is the default in VirtualRepeatingInput constructor

	// [ModSetting("aaaaaa", Section = bbbb)]
	// public float ReverserStepSize => ReverserStepSizePercent / 100f;
	// public int ReverserStepSizePercent = 10;
	// private string ReverserStepSizePercent_text = null;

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

	//other tweaks
	private const string others = "Other tweaks";
	
	[ModSetting("Enable console patch. There is a bug in Railroader where the console would close when you try to type something. Enable this to get rid of that bug.", Section = others)]
	public bool EnableConsolePatch = false;
	
	[ModSetting("Flip switches from further away when you zoom in with your camera", Section = others)]
	public bool ZoomDependentSwitchRange = true;

	//logging stuff
	private const string logging = "Logging";
	
	[ModSetting("Log messages to the in-game console as well as Player.log", Section = logging)]
	public bool LogToConsole = false;
	
	[ModSetting("Enable debug messages", Section = logging)]
	public bool EnableDebugLogs = false;
}
