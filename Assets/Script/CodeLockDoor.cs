using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;

public class CodeLockDoor : MonoBehaviour
{
    public static HashSet<string> unlockedDoors = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]

    static void ResetUnlockedDoors()
    {
        unlockedDoors.Clear();
    }

    public string doorID = "CodeDoor_1";
    public string correctCode = "2397";
    public float interactDistance = 2.2f;

    public GameObject lockCanvasPanel;
    public TMP_Text displayText;
    public GameObject openDoorObject;
    public GameObject closedDoorObject;
    public GameObject dialoguePanel;

    private string currentInput = "";
    private Transform playerTransform;
    private Collider2D doorCollider;

    void Start()
    {
        if (unlockedDoors.Contains(doorID))
        {
            UnlockDoor();
            return;
        }

        doorCollider = GetComponent<Collider2D>();
        GameObject playerObj = GameObject.Find("player");
        if (playerObj != null) playerTransform = playerObj.transform;

    }

    
    void Update()
    {
        if (lockCanvasPanel != null && lockCanvasPanel.activeSelf) 
        {
            if (Input.GetKeyDown(KeyCode.Escape)) CloseLock();
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (doorCollider != null && doorCollider.OverlapPoint(touchPos))
            {
                if (playerTransform != null && Vector2.Distance(playerTransform.position, transform.position) <= interactDistance)
                {
                    OpenLock();
                }
            }
        }
    }

    public void OpenLock()
    {
        if (lockCanvasPanel != null)
        {
            lockCanvasPanel.SetActive(true);
            ClearCode();
        }

    }

    public void CloseLock()
    {
        if (lockCanvasPanel != null) lockCanvasPanel.SetActive(false);
    }

    public void AddDigit(string digit)
    {
        if (currentInput.Length >= correctCode.Length) return;

        currentInput += digit;
        UpdateDisplay();
    }

    public void ClearCode()
    {
        currentInput = "";
        UpdateDisplay();
    }

    public void CheckCode()
    {
        if (currentInput == correctCode)
        {
            unlockedDoors.Add(doorID);
            CloseLock();
            UnlockDoor();
        }
        else
        {
            if (displayText != null) displayText.text = "ERR";
            currentInput = "";
        }
    }

    private void UpdateDisplay()
    {
        if (displayText != null)
        {
            displayText.text = currentInput.PadRight(correctCode.Length, '_');
        }
    }
    
    private void UnlockDoor()
    {
        if (openDoorObject != null) openDoorObject.SetActive(true);
        if (closedDoorObject != null) closedDoorObject.SetActive(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        gameObject.SetActive(false);
    }


}
