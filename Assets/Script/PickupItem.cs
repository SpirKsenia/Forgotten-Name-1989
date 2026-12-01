using System.Collections.Generic;
using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public static HashSet<string> collectedItems = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticData()
    {
        collectedItems.Clear();
    }
    
    public string itemName = "glasses";
    public Sprite itemIcon;
    public float pickupDistance = 2.0f;

    public bool isMemory = false;
    [TextArea(3, 6)]
    public string memoryText = "Запись в дневнике";

    private Transform playerTransform;
    private Collider2D itemCollider;
    
    void Start()
    {
        if (collectedItems.Contains(itemName))
        {
            Destroy(gameObject); 
            return;
        }

        itemCollider = GetComponent<Collider2D>();
        GameObject playerObj = GameObject.Find("player");
        if (playerObj != null) playerTransform = playerObj.transform;

    }

    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (itemCollider != null  && itemCollider.OverlapPoint(touchPos))
            {
                if (playerTransform != null && Vector2.Distance(playerTransform.position, transform.position) <= pickupDistance)
                {

                    if (isMemory)
                    {
                        collectedItems.Add(itemName);
                        if (DiaryManager.instance != null)
                        {
                            DiaryManager.instance.AddMemory(memoryText);
                        }
                        Destroy(gameObject);

                    }

                    else
                    {
                        if (InventoryManager.instance.AddItem(itemName, itemIcon))
                        {
                            collectedItems.Add(itemName);
                            Destroy(gameObject);
                        }
                    }
                    
                }
            }
        }
    }
}
