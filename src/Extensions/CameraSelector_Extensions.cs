namespace better_mouse_mod.Extensions;

public static class CameraSelector_Extensions
{
	/// <summary>
	/// Put the player in the seat of newSelectedCar. Same as CameraSelector.JumpToSeat but doesn't switch to first person camera
	/// </summary>
	public static void JumpToSeatWithoutCameraChange(this CameraSelector deez, Model.Car car)
	{
		var bestSeat = deez.FindBestSeat(car, deez.character.character.Seat);
		if (bestSeat is null) // no unoccupied seats
		{
			deez.character.JumpToCar(car);
		}
		else // yes unoccupied seat(s)
		{
			deez.character.JumpTo(bestSeat.FootPosition, bestSeat.transform.rotation);
			deez.character.Sit(bestSeat);
		}
	}
}