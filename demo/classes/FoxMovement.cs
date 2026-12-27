// The rules for how the fox moves.
public static class FoxMovement
{
	// Gap kept between the fox and the left/right screen edges.
	public const float BUFFER = 50.0f;

	// The fox's X position after one physics step, kept inside the screen.
	//   input: -1 (left) to 1 (right), as returned by Input.GetAxis
	//   speed: pixels per second
	//   delta: seconds since the previous step
	public static float NextX(float currentX, float input, float speed, float delta, float screenLeft, float screenRight)
	{
		float movedX = currentX + input * speed * delta;
		float min = screenLeft + BUFFER;
		float max = screenRight - BUFFER;

		if (movedX < min)
		{
			return min;
		}

		if (movedX > max)
		{
			return max;
		}

		return movedX;
	}
}
