using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ItemReceiver : MonoBehaviour
{
    public static HashSet<string> usedReceivers = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetUsedReceivers()
    {
        usedReceivers.Clear();
    }

    public string receiverID = "door_room1";
    public string requiredItemName = "Glasses";
    public bool loadNextScene = true;
    public string nextSceneName = "room2";

    
    public bool consumeItem = true;

    public float interactiveDistance = 2.5f;
    public GameObject dialoguePanel;
    public TMP_Text dialogueTextUi;
    [TextArea(2, 4)]
    public string lockedPhrase = "Дверь заперта";

    [Header("если не загружается сцена")]
    public UnityEvent onItemUsed;

    private Transform playerTransform;
    private Collider2D objCollider;
    
    void Start()
    {
        objCollider = GetComponent<Collider2D>();
        GameObject playerObj = GameObject.Find("player");
        if (playerObj != null) playerTransform = playerObj.transform;

        if (!string.IsNullOrEmpty(receiverID) && usedReceivers.Contains(receiverID))
        {
            onItemUsed.Invoke();
        }
    }

    void Update()
    {
        if (DraggableItem.isDraggingItem) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (objCollider != null && objCollider.OverlapPoint(touchPos))
            {
                if (playerTransform != null && Vector2.Distance(playerTransform.position, transform.position) <= interactiveDistance)
                {
                    if (dialoguePanel != null && dialogueTextUi != null)
                    {
                        dialogueTextUi.text = lockedPhrase;
                        dialoguePanel.SetActive(true);
                    }
                }
            }
            else if (dialoguePanel != null && dialoguePanel.activeSelf)
            {
                dialoguePanel.SetActive(false);
            }
        }
        if (dialoguePanel != null && dialoguePanel.activeSelf && playerTransform != null)
        {
            if (Vector2.Distance(playerTransform.position, transform.position) >interactiveDistance + 0.5f)
            {
                dialoguePanel.SetActive(false);
            }
        }
    }


    public void UseItem()
    {

        if (!string.IsNullOrEmpty(receiverID))
        {
            usedReceivers.Add(receiverID);
        }

        if (loadNextScene)
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            onItemUsed.Invoke();
        }
    }
}
