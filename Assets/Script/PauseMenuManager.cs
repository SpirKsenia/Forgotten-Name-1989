using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    public static PauseMenuManager Instance;
    public GameObject pausePanel;
    public GameObject gameplayHUD;
    public string mainMenuSceneName = "main";

    public static string lastSavedRoom = "";
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isMainMenu = (scene.name == mainMenuSceneName || scene.name == "Intro");
        if (gameplayHUD != null)
        {
            gameplayHUD.SetActive(!isMainMenu);
        }

        if (!isMainMenu)
        {
            lastSavedRoom = scene.name;
            PlayerPrefs.SetString("SavedRoom", scene.name);
            PlayerPrefs.Save();
        }
    }

    public void PauseGame()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);

        if (gameplayHUD != null) gameplayHUD.SetActive(false);
        PlayerPrefs.SetString("SavedRoom", lastSavedRoom);
        PlayerPrefs.Save();

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void ContinueSavedGame()
    {
        Time.timeScale = 1f;
        string roomToLoad = !string.IsNullOrEmpty(lastSavedRoom)
            ? lastSavedRoom
            : PlayerPrefs.GetString("SavedRoom", "");
        if (!string.IsNullOrEmpty(roomToLoad))
        {
            SceneManager.LoadScene(roomToLoad);
        }
        
    }

}
