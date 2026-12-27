using System;

// Tests for demo/logic/DiceRules.cs
//
// The tests use a pretend screen from x=0 to x=1000. With the 80 pixel
// margin, dice may appear anywhere from x=80 to x=920.
public class DiceRulesTests
{
	private const float SCREEN_LEFT = 0f;
	private const float SCREEN_RIGHT = 1000f;

	[Theory]
	[InlineData(0f, 80f)]     // lowest random number  -> left margin
	[InlineData(0.5f, 500f)]  // middle random number  -> middle of the screen
	[InlineData(1f, 920f)]    // highest random number -> right margin
	public void Spawn_x_spreads_across_the_screen_between_the_margins(float random01, float expectedX)
	{
		float x = DiceRules.SpawnX(SCREEN_LEFT, SCREEN_RIGHT, random01);

		Assert.Equal(expectedX, x);
	}

	[Fact]
	public void Spawn_x_never_overlaps_the_screen_edges()
	{
		// A fixed seed gives the same "random" numbers on every run,
		// so the test cannot pass one day and fail the next.
		var random = new Random(12345);

		for (int i = 0; i < 1000; i++)
		{
			float x = DiceRules.SpawnX(SCREEN_LEFT, SCREEN_RIGHT, random.NextSingle());

			Assert.InRange(x, SCREEN_LEFT + DiceRules.BUFFER, SCREEN_RIGHT - DiceRules.BUFFER);
		}
	}

	[Fact]
	public void Spawns_just_above_the_top_of_the_screen()
	{
		Assert.Equal(-80f, DiceRules.SpawnY(0f));
		Assert.Equal(20f, DiceRules.SpawnY(100f));
	}

	[Theory]
	[InlineData(0f)]
	[InlineData(0.25f)]
	[InlineData(0.49f)]
	public void Lower_half_of_random_numbers_spins_one_way(float random01)
	{
		Assert.Equal(-DiceRules.ROTATION_SPEED, DiceRules.RotationSpeed(random01));
	}

	[Theory]
	[InlineData(0.5f)]
	[InlineData(0.75f)]
	[InlineData(1f)]
	public void Upper_half_of_random_numbers_spins_the_other_way(float random01)
	{
		Assert.Equal(DiceRules.ROTATION_SPEED, DiceRules.RotationSpeed(random01));
	}

	[Fact]
	public void Spins_one_full_turn_per_second()
	{
		Assert.Equal(MathF.Tau, DiceRules.ROTATION_SPEED);
	}

	[Theory]
	[InlineData(0f, false)]      // top of the screen
	[InlineData(777f, false)]    // just above the bottom
	[InlineData(778f, false)]    // exactly on the bottom edge still counts as on screen
	[InlineData(778.5f, true)]   // past the bottom
	[InlineData(2000f, true)]    // far below
	public void Is_off_screen_only_once_past_the_bottom(float y, bool expected)
	{
		const float screenBottom = 778f;

		Assert.Equal(expected, DiceRules.IsOffScreen(y, screenBottom));
	}
}
