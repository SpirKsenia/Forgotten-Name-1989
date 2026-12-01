using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using Unity.VisualScripting;


public class PuzzleDoor: MonoBehaviour
{
    public bool isUnlocked = false;
    public string nextRoomSceneName;

    public float interactDistance = 3.5f;
    private Transform playerTransform;

    public GameObject closedDoorSprite;
    public GameObject openDoorSprite;

    public int requiredMemories = 5;
    public TextMeshProUGUI heroSpeechText;

    public GameObject dialoguePanel;   
    public TextMeshProUGUI dialogueTextUi;

    public string puzzleSolvedText = "Какой-то звук, похожк дверь открылась";
    public string notEnoughMemoriesText = "Дверь открыта, но кажется что я что-то упустил...";
    public string lockedDoorText = "Дверь закрыта. На ней какой-то странный замок и что мне делать чтобы она открылась?";


    private bool playerIsNear = false;
    public void UnlockedDoor()
    {
        isUnlocked = true;

        if (closedDoorSprite != null ) closedDoorSprite.SetActive( false );
        if (openDoorSprite !=null ) openDoorSprite.SetActive(true);

        if (!HasAllMemories())
        {
            ShowPhrase(notEnoughMemoriesText);
        }
        else
        {
            ShowPhrase(puzzleSolvedText);
        }
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerIsNear = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerIsNear = false;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 clickPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D[] hits = Physics2D.OverlapPointAll(clickPos);

            foreach (Collider2D hit in hits)
            {
                if (hit.gameObject == gameObject)
                {
                    if (playerTransform == null || Vector2.Distance(transform.position, playerTransform.position) <= interactDistance)
                    {
                        InteractWhithDoor();
                    }
                    break;
                }
            }
        }
    }

    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;
        if (Input.touchCount > 0)
            return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        return EventSystem.current.IsPointerOverGameObject();
    }

    public void InteractWhithDoor()
    {
        Debug.Log("1. Вошли в InteractWhithDoor! isUnlocked = " + isUnlocked);
        if (!isUnlocked)
        {
            ShowPhrase(lockedDoorText);
            return;
        }

        if (HasAllMemories())
        {
            if (!string.IsNullOrEmpty(nextRoomSceneName))
            {
                SceneManager.LoadScene(nextRoomSceneName);
            }
        }
        else
        {
            ShowPhrase(notEnoughMemoriesText);
        }
    }

    private bool HasAllMemories()
    {
        if (DiaryManager.instance != null)
        {
            bool result = DiaryManager.instance.HashAllMemories(requiredMemories);
            Debug.Log("Проверка двери! Результат: " + result + " (требуется: " + requiredMemories + ")");
            return DiaryManager.instance.HashAllMemories(requiredMemories);
        }
        Debug.LogError("ОШИБКА: DiaryManager.instance равен NULL! Он потерялся при переходе между сценами.");
        return false;
    }

    private void ShowPhrase(string phrase)
    {
        StopAllCoroutines();
        StartCoroutine(ShowHeroPhraseRoutine(phrase));
    }

    private IEnumerator ShowHeroPhraseRoutine(string phrase)
    {
        if (dialoguePanel != null && dialogueTextUi != null)
        {
            
            dialogueTextUi.text = phrase;
            dialoguePanel.SetActive(true);

            yield return new WaitForSeconds(3.5f);

            heroSpeechText.gameObject.SetActive(false);

            dialoguePanel.SetActive(false);
           
        }
    }
    
}
