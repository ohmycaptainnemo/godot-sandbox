// Tests for demo/logic/ScoreKeeper.cs
public class ScoreKeeperTests
{
	[Fact]
	public void Starts_at_zero()
	{
		var score = new ScoreKeeper();

		Assert.Equal(0, score.Score);
		Assert.Equal("0000", score.DisplayText);
	}

	[Fact]
	public void Each_eaten_dice_adds_one_point()
	{
		var score = new ScoreKeeper();

		score.AddPoint();
		score.AddPoint();
		score.AddPoint();

		Assert.Equal(3, score.Score);
	}

	// [Theory] runs the same test once for each [InlineData] row.
	[Theory]
	[InlineData(1, "0001")]
	[InlineData(12, "0012")]
	[InlineData(123, "0123")]
	[InlineData(1234, "1234")]
	public void Label_text_is_padded_to_four_digits(int points, string expectedText)
	{
		var score = new ScoreKeeper();

		for (int i = 0; i < points; i++)
		{
			score.AddPoint();
		}

		Assert.Equal(expectedText, score.DisplayText);
	}

	[Fact]
	public void Label_text_is_not_cut_off_past_four_digits()
	{
		var score = new ScoreKeeper();

		for (int i = 0; i < 12345; i++)
		{
			score.AddPoint();
		}

		Assert.Equal("12345", score.DisplayText);
	}

	[Fact]
	public void Reset_goes_back_to_zero()
	{
		var score = new ScoreKeeper();
		score.AddPoint();
		score.AddPoint();

		score.Reset();

		Assert.Equal(0, score.Score);
		Assert.Equal("0000", score.DisplayText);
	}
}
