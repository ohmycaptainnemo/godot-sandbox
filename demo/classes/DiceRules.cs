using System;


// The rules for how a dice spawns, falls and leaves the screen.
public static class DiceRules
{
    // Falling speed in pixels per second.
    public const float SPEED = 100.0f;

    // Spin speed in radians per second. Tau is 2*pi, one full turn.
    public const float ROTATION_SPEED = MathF.Tau;

    // Top, left and right margins based on the dice rough size. Do not want dice overlap with screen edges.
    public const float BUFFER = 80f;

    // Where a new dice appears horizontally.
    //   random01: a random number from 0 to 1 (GD.Randf() in the game)
    public static float SpawnX(float screenLeft, float screenRight, float random01)
    {
        float min = screenLeft + BUFFER;
        float max = screenRight - BUFFER;
        return min + (max - min) * random01;
    }

    // A new dice starts just above the top of the screen.
    public static float SpawnY(float screenTop)
    {
        return screenTop - BUFFER;
    }

    // Half of the dice spin one way and half the other.
    //   random01: a random number from 0 to 1 (GD.Randf() in the game)
    public static float RotationSpeed(float random01)
    {
        return random01 < 0.5f ? -ROTATION_SPEED : ROTATION_SPEED;
    }

    // A dice that falls past the bottom of the screen ends the game.
    public static bool IsOffScreen(float y, float screenBottom)
    {
        return y > screenBottom;
    }
}
