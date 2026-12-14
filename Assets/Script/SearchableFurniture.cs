using UnityEngine;
using TMPro;
using System.Collections.Generic;
using Unity.VisualScripting;

public class SearchableFurniture : MonoBehaviour
{
    public static HashSet<string> searchedObjects = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSearched() => searchedObjects.Clear();

    public string furnitureID = "Shelf_room2";
    public float interactdistance = 2.0f;

    public GameObject hiddenMemoryItem;
    public GameObject dialoguePanel;
    public TMP_Text dialogueTextUi;

    [TextArea(2, 4)]
    public string searchPhrase = "Внутри ящика что-то застряло...";

    private Transform playerTransform;
    private Collider2D objCollider;

   

void Start()
    {
        objCollider = GetComponent<Collider2D>();
        GameObject playerObj = GameObject.Find("player");

        if (playerObj != null) playerTransform = playerObj.transform;

        if (searchedObjects.Contains(furnitureID) && hiddenMemoryItem != null)
        {
            PickupItem pickup = hiddenMemoryItem.GetComponent<PickupItem>();
            if (pickup == null || !PickupItem.collectedItems.Contains(pickup.itemName))
            {
                hiddenMemoryItem.SetActive(true);
            }
        }
    }

    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            
            if (objCollider != null && objCollider.OverlapPoint(touchPos))
            {
                if (playerTransform != null && Vector2.Distance(playerTransform.position, transform.position) <= interactdistance)
                {
                    if (!searchedObjects.Contains(furnitureID))
                    {
                        bool itemAlreadyTaken = false;
                        if (hiddenMemoryItem != null)
                        {
                            PickupItem pickup = hiddenMemoryItem.GetComponent<PickupItem>();
                            if (pickup != null && PickupItem.collectedItems.Contains(pickup.itemName))
                            {
                                itemAlreadyTaken = true;
                            }
                        }




                        if (!itemAlreadyTaken)
                        {
                            if (!searchedObjects.Contains(furnitureID))
                            {
                                searchedObjects.Add(furnitureID);
                                if (hiddenMemoryItem != null) hiddenMemoryItem.SetActive(true);
                            }

                            if (dialoguePanel != null && dialogueTextUi != null)
                            {

                            }
                            dialogueTextUi.text = searchPhrase;
                            dialoguePanel.SetActive(true);
                        }
                    }
                } 
            }
            else if (dialoguePanel != null && dialoguePanel.activeSelf)
            {
                dialoguePanel.SetActive(false);
            }
        }
    }
}
