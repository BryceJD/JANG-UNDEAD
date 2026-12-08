using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseHandler : MonoBehaviour
{
    //Other scripts check this so they can ignore input while the game is paused
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject pausePanel;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
        SetPaused(false);
    }

    private void OnDestroy()
    {
        //Time.timeScale carries over into the next scene, so never leave it at zero
        SetPaused(false);
    }

    // Update is called once per frame
    void Update()
    {
        //In a browser Escape also leaves fullscreen, so P pauses as well
        bool pausePressed = Input.GetButtonDown("Cancel") || Input.GetKeyDown(KeyCode.P);
        if (!pausePressed) return;

        //The game-over screen has its own buttons
        if (health != null && health.IsDead) return;

        SetPaused(!IsPaused);
    }

    //Clicking outside the game (another window, or itch.io's fullscreen button) pauses a run.
    //Run In Background (Player settings) keeps the game drawing meanwhile, so the pause menu
    //shows instead of a frozen or blank picture.
    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus || IsPaused) return;
        if (health != null && health.IsDead) return;

        SetPaused(true);
    }

    //This function is added to onClick on the Resume button
    public void Resume()
    {
        SetPaused(false);
    }

    //This function is added to onClick on the Restart button
    public void Restart()
    {
        SetPaused(false);
        SceneManager.LoadScene(SceneNames.Game);
    }

    //This function is added to onClick on the Main Menu button
    public void LoadMainMenu()
    {
        SetPaused(false);
        SceneManager.LoadScene(SceneNames.MainMenu);
    }

    private void SetPaused(bool paused)
    {
        IsPaused = paused;

        //Stops everything that runs on game time: animations, timers and WaitForSeconds
        Time.timeScale = paused ? 0f : 1f;
        //Pauses the music and every sound effect
        AudioListener.pause = paused;

        if (pausePanel != null)
        {
            pausePanel.SetActive(paused);
        }
    }
}
