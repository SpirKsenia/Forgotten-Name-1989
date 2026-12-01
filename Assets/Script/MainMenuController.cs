using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class MainMenuController : MonoBehaviour
{
    public Button continueButton;
    public string firstRoomName = "SampleScene";

    public GameObject settingsPanel;
    

    private static bool isMusicMuted = false;

    void Start()
    {
        bool hasSave = !string.IsNullOrEmpty(PauseMenuManager.lastSavedRoom) ||
            PlayerPrefs.HasKey("SavedRoom");

        if (continueButton != null )
        {
            continueButton.interactable = hasSave;
        }
    }

    public void OnClickontinue()
    {
        if (PauseMenuManager.Instance != null)
        {
            PauseMenuManager.Instance.ContinueSavedGame();
        }
        else
        {
            string savedRoom = PlayerPrefs.GetString("SavedRoom", firstRoomName);
            SceneManager.LoadScene(savedRoom);
        }
    }

    
    public void OnClickNewGame()
    {
        PlayerPrefs.DeleteKey("SavedRoom");
        PauseMenuManager.lastSavedRoom = "";

        if (InventoryManager.instance != null)
        {
            Destroy(InventoryManager.instance.transform.root.gameObject);
        }

        SceneManager.LoadScene(firstRoomName);
    }

    
}
