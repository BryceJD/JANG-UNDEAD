using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Goes on the DeathScreen canvas. The death animation fades that canvas in;
// Health then calls Show() to add the score and the buttons.
public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    //Holds the score text and the buttons. Switched off until the player dies
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;

    private void Awake()
    {
        gameOverPanel.SetActive(false);
    }

    public void Show(int finalScore)
    {
        //Saves the score if it is the best so far on this device
        bool isNewBest = BestScore.Submit(finalScore);

        finalScoreText.text = "Score: " + finalScore;
        bestScoreText.text = (isNewBest ? "New Best: " : "Best: ") + BestScore.Value;
        gameOverPanel.SetActive(true);

        //The canvas group ignores clicks during play so it never blocks a shot
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    //This function is added to onClick on the Retry button
    public void Retry()
    {
        SceneManager.LoadScene(SceneNames.Game);
    }

    //This function is added to onClick on the Main Menu button
    public void LoadMainMenu()
    {
        SceneManager.LoadScene(SceneNames.MainMenu);
    }
}
