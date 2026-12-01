using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;
public class DiaryManager : MonoBehaviour
{
    public static DiaryManager instance;

    public int collectedMemoriesCount = 0;

    public bool HashAllMemories(int requiredCount = 5)
    {
        return unlockedMemories.Count >= requiredCount;
    }

    public GameObject diaryWindow;
    public TMP_Text[] entryFields;

    public int totalMemoriesNeeded = 5;
    public GameObject dialoguePanel;
    public TMP_Text dialogueTextUi;

    public string newMemoryPhrase = "В дневнике появилась новая запись...";

    [TextArea(2, 4)]
    public string allMemoriesPhrase = "Похоже я не один ребонок в семье... но как? И где тогда мой близнец...";
    private static bool finalPhraseShown = false;

    public static List<string> unlockedMemories = new List<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetMemories()
    {
        unlockedMemories.Clear();
        finalPhraseShown = false;
    }

    void Awake()
    {
        instance = this;
        UpdateDiaryUI();
    }
    void Start()
    {
        UpdateDiaryUI();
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
        UpdateDiaryUI();
    }

    public void ToggleDiary()
    {
        if (diaryWindow != null)
        {
            bool isOpening = !diaryWindow.activeSelf;
            diaryWindow.SetActive(!diaryWindow.activeSelf);
            UpdateDiaryUI();

            if (!isOpening && !finalPhraseShown && unlockedMemories.Count >= totalMemoriesNeeded)
            {
                finalPhraseShown=true;
                ShowPhrase(allMemoriesPhrase, 5f);
            }
        }
    }
    public void AddMemory(string text)
    {
        if (!unlockedMemories.Contains(text))
        {
            unlockedMemories.Add(text);
            ShowPhrase(newMemoryPhrase, 3f);
        }
        UpdateDiaryUI();

    }

    public void ShowPhrase(string phrase, float duration)
    {
        if (EndingSequence.Instance != null && EndingSequence.Instance.IsEndingActive()) return;
        if (dialoguePanel != null && dialogueTextUi != null)
        {
            StopAllCoroutines();
            dialogueTextUi.text = phrase;
            dialoguePanel.SetActive(true);
            StartCoroutine(HideDialogueAfterDelay(duration));
        }
        else
        {
            Debug.Log(phrase);
        }
    }

    private IEnumerator HideDialogueAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (EndingSequence.Instance != null && EndingSequence.Instance.IsEndingActive()) yield break;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    public void UpdateDiaryUI()
    {
        if (entryFields == null) return;

        for (int i = 0; i< entryFields.Length; i++)
        {
            if (entryFields[i] == null) continue;

            if (i < unlockedMemories.Count)
            {
                entryFields[i].text = unlockedMemories[i];
            }
            else
            {
                entryFields[i].text = "Воспоминание не найдено";
            }
        }
    }
}
