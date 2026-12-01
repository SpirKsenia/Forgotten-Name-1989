using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using Unity.VisualScripting;

public class EndingSequence : MonoBehaviour
{
    public static EndingSequence Instance;

    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueTextUI;

    [TextArea(2, 5)]
    public string introPhrase = "Это был сон. Что за тени я постоянно видел...";
    public float introReadTime = 3.5f;

    [TextArea(3, 6)]
    public string finalPhrase = "Это фотография нашей семьи. На снимке мама, папа, я и… мой брат-близнец?";
    public float finalReadTime = 5.0f;

    public CanvasGroup fadeScreen;
    public float fadeDuration = 2.0f;
    public string mainMenuSceneName = "main";

    private bool isEndingStarted = false;
    
    void Awake()
    {
        Instance = this;

        if (fadeScreen != null)
        {
            fadeScreen.alpha = 0f;
            fadeScreen.blocksRaycasts = false;
            fadeScreen.interactable = false;
        }
    }

    void Start()
    {
        StartCoroutine(ShowIntroPhrase()); 
    }
    public bool IsEndingActive()
    {
        return isEndingStarted;
    }

    private IEnumerator ShowIntroPhrase()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (dialogueTextUI != null) dialogueTextUI.text = introPhrase;

        yield return new WaitForSeconds(introReadTime);

        if (!isEndingStarted && dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    public void TriggerFinalEnding()
    {
        if (isEndingStarted) return;
        isEndingStarted= true;

        if (DiaryManager.instance != null)
        {
            DiaryManager.instance.StopAllCoroutines();
        }

        StopAllCoroutines();
        StartCoroutine(PlayEndingRoutine());
    }

    private IEnumerator PlayEndingRoutine()
    {
        if (dialoguePanel != null) 
            dialoguePanel.SetActive(true);
        if (dialogueTextUI != null) 
            dialogueTextUI.text = finalPhrase;

        yield return new WaitForSeconds(finalReadTime);
        
        
        if (fadeScreen != null)
        {
            fadeScreen.gameObject.SetActive(true);
            fadeScreen.blocksRaycasts = true;
            fadeScreen.interactable = true;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                fadeScreen.alpha = Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }
        }

        PlayerPrefs.DeleteKey("SavedRoom");
        PauseMenuManager.lastSavedRoom = "";

        InventoryManager.ClearAll();
        PickupItem.collectedItems.Clear();
        DiaryManager.unlockedMemories.Clear();

        if (DiaryManager.instance != null)
        {
            DiaryManager.instance.collectedMemoriesCount = 0;
            DiaryManager.instance.UpdateDiaryUI();
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    
}
