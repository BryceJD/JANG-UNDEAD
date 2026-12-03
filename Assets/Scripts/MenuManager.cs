using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject quitButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //A game running in a browser tab cannot close itself, so Quit would do nothing there
        if (Application.platform == RuntimePlatform.WebGLPlayer && quitButton != null)
        {
            quitButton.SetActive(false);
        }
    }

    //public function
    public void PlayGame()
    {
        SceneManager.LoadScene(SceneNames.Game);
       
    }
    //This funtion is added to onClick on the button object

    public void Quit()
    {
        Application.Quit();
    }
    
}
