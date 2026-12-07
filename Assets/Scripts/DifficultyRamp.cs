// The maths behind the difficulty ramp. It has no Unity types in it,
// so it can be checked outside the editor.
public static class DifficultyRamp
{
    // How far along the ramp the player is: 0 at the start of a run,
    // 1 once the score reaches scoreForMaxDifficulty, and it stays at 1 after that.
    public static float Progress(int score, int scoreForMaxDifficulty)
    {
        if (scoreForMaxDifficulty <= 0) return 1f;
        if (score <= 0) return 0f;
        if (score >= scoreForMaxDifficulty) return 1f;

        return (float)score / scoreForMaxDifficulty;
    }

    // The value to use right now, somewhere between the starting value and the hardest value.
    public static float Scale(float valueAtStart, float valueAtMax, float progress)
    {
        if (progress <= 0f) return valueAtStart;
        if (progress >= 1f) return valueAtMax;

        return valueAtStart + (valueAtMax - valueAtStart) * progress;
    }
}
