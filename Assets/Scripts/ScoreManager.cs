using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [SerializeField] private TextMeshProUGUI scoreText;
    //Played once for every point (the coin sound)
    [SerializeField] private AudioSource scoreSound;
    

    private int currentScore;
    private int startingScore = 0;

    public int CurrentScore => currentScore;

    private void Awake()
    {
        instance = this;    
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentScore = startingScore;
        UpdateDisplay();
    }

    public void IncreaseScoreByOne() 
    {
        // TODO: increase score number by one
        currentScore++;
        UpdateDisplay();

        if (scoreSound != null)
        {
            //PlayOneShot lets a coin finish ringing when the next kill comes quickly
            scoreSound.PlayOneShot(scoreSound.clip);
        }
    }

    private void UpdateDisplay()
    {
        // TODO: update the score text to equal the score number
        scoreText.text = "Score: " + currentScore;
    }
}
