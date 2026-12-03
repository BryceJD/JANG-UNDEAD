using UnityEngine;

// The best score so far, kept on the device between runs.
// PlayerPrefs is saved with the game: on a computer in the player's settings,
// in a browser in that browser's own storage for the page.
public static class BestScore
{
    private const string Key = "BestScore";

    public static int Value
    {
        get { return PlayerPrefs.GetInt(Key, 0); }
    }

    // Saves the score if it beats the best so far. Returns true when it does.
    public static bool Submit(int score)
    {
        if (score <= Value) return false;

        PlayerPrefs.SetInt(Key, score);
        PlayerPrefs.Save();
        return true;
    }
}
