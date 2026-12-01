using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public string firstGameScene = "SampleScene";

    public GameObject settingsPanel;
    public TMP_Text musicButtonText;

    private static bool isMusicMuted = false;

    void Start()
    {
        ApplyAudioState();
    }

    public void StartGame()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        
        DiaryManager.unlockedMemories.Clear();
        if (DiaryManager.instance != null)
        {
            DiaryManager.instance.collectedMemoriesCount = 0;
            DiaryManager.instance.UpdateDiaryUI();
        }

        PickupItem.collectedItems.Clear();

        
        InventoryManager.ClearAll();

        if (InventoryManager.instance != null && InventoryManager.instance.inventoryWindow != null)
        {
            InventoryManager.instance.inventoryWindow.SetActive(false);
        }

        SceneManager.LoadScene(firstGameScene);
    }



    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Выход");
    }

    public void ToggleSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(!settingsPanel.activeSelf);
        }
    }

    public void ToggleMusic()
    {
        isMusicMuted = !isMusicMuted;
        ApplyAudioState();
    }

    public void ApplyAudioState()
    {
        AudioListener.volume = isMusicMuted ? 0f :1f;

        if (musicButtonText != null)
        {
            musicButtonText.text = isMusicMuted ? "Музыка: ВЫКЛ" : "Музыка: ВКЛ";
        }
    }
}
