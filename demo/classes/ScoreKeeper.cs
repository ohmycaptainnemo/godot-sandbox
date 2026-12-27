// Keeps the player's score.
public class ScoreKeeper
{
	public int Score { get; private set; }

	// The text for the score label: at least four digits, e.g. "0007".
	public string DisplayText => Score.ToString("D4");

	public void AddPoint()
	{
		Score++; // No need to check for overflow, no way anyone will play this game for that long XD
	}

	public void Reset()
	{
		Score = 0;
	}
}
