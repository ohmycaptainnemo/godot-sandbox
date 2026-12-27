// Tests for demo/logic/FoxMovement.cs
//
// The tests use a pretend screen from x=0 to x=1000, the fox's real speed
// (300 pixels per second, set in fox.tscn) and a half-second step, so the
// fox moves exactly 150 pixels per step and the numbers are easy to check.
public class FoxMovementTests
{
	private const float SPEED = 300f;
	private const float DELTA = 0.5f;
	private const float SCREEN_LEFT = 0f;
	private const float SCREEN_RIGHT = 1000f;

	private static float Step(float currentX, float input)
	{
		return FoxMovement.NextX(currentX, input, SPEED, DELTA, SCREEN_LEFT, SCREEN_RIGHT);
	}

	[Fact]
	public void Stays_put_with_no_input()
	{
		Assert.Equal(500f, Step(500f, 0f));
	}

	[Fact]
	public void Moves_right_when_right_is_held()
	{
		Assert.Equal(650f, Step(500f, 1f));
	}

	[Fact]
	public void Moves_left_when_left_is_held()
	{
		Assert.Equal(350f, Step(500f, -1f));
	}

	[Fact]
	public void Half_pressed_stick_moves_half_as_far()
	{
		Assert.Equal(575f, Step(500f, 0.5f));
	}

	[Fact]
	public void Stops_at_the_right_edge()
	{
		// 940 + 150 would be 1090; the limit is 1000 - 50.
		Assert.Equal(950f, Step(940f, 1f));
	}

	[Fact]
	public void Stops_at_the_left_edge()
	{
		// 60 - 150 would be -90; the limit is 0 + 50.
		Assert.Equal(50f, Step(60f, -1f));
	}

	[Fact]
	public void Is_pulled_back_in_if_it_starts_outside_the_screen()
	{
		Assert.Equal(950f, Step(5000f, 0f));
		Assert.Equal(50f, Step(-5000f, 0f));
	}

	[Fact]
	public void Edges_follow_a_screen_that_does_not_start_at_zero()
	{
		float atLeftEdge = FoxMovement.NextX(0f, 0f, SPEED, DELTA, 100f, 900f);
		float atRightEdge = FoxMovement.NextX(2000f, 0f, SPEED, DELTA, 100f, 900f);

		Assert.Equal(150f, atLeftEdge);
		Assert.Equal(850f, atRightEdge);
	}

	[Fact]
	public void Never_leaves_the_screen_however_long_a_key_is_held()
	{
		float x = 500f;

		for (int i = 0; i < 100; i++)
		{
			x = Step(x, 1f);
			Assert.InRange(x, SCREEN_LEFT + FoxMovement.BUFFER, SCREEN_RIGHT - FoxMovement.BUFFER);
		}

		Assert.Equal(950f, x);
	}
}
