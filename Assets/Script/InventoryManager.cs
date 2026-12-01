using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    
    static void ResetStaticData()
    {
        items.Clear();
        itemSprites.Clear();
    }

    public GameObject inventoryWindow;
    public Image[] slotImages;

    public static List<string> items = new List<string>();
    private static List<Sprite> itemSprites = new List<Sprite>();

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(transform.root.gameObject);
        }
        else
        {
            Destroy(transform.root.gameObject);
            return;
        }
        
    }

    void Start()
    {
        UpdateUI();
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
        UpdateUI();
    }

    public void ToggleInventory()
    {
        if (inventoryWindow != null)
        {
            inventoryWindow.SetActive(!inventoryWindow.activeSelf);
        }
    }

    public bool AddItem(string itemName, Sprite icon)
    {
        if (items.Count >= slotImages.Length)
        {
            if (DiaryManager.instance != null)
            {
                DiaryManager.instance.ShowPhrase("В инвентаре нет места", 3f);
            }
            return false;
        }


        if (items.Contains(itemName)) return false;

        items.Add(itemName);
        itemSprites.Add(icon);
        UpdateUI();
        return true;
    }
    public void RemoveItem(string itemName)
    {
        int index = items.IndexOf(itemName);
        if (index != -1)
        {
            items.RemoveAt(index);
            itemSprites.RemoveAt(index);
            UpdateUI();
        }
    }
    public void UpdateUI()
    {
        if (this == null || gameObject == null) return;
        if (slotImages == null || slotImages.Length ==0) return;

        if (items == null) items = new List<string>();
        if (itemSprites == null) itemSprites = new List<Sprite>();

        for (int i = 0; i < slotImages.Length; i++)
        {
            try
            {
                if (slotImages[i] == null) continue;

                if (i < itemSprites.Count && i < items.Count)
                {
                    slotImages[i].sprite = itemSprites[i];
                    slotImages[i].preserveAspect = true;
                    slotImages[i].color = Color.white;

                    DraggableItem draggable = slotImages[i].GetComponent<DraggableItem>();
                    if (draggable != null)
                    {
                        draggable.itemName = items[i];
                    }

                }
                else
                {
                    slotImages[i].sprite = null;
                    slotImages[i].color = new Color(1, 1, 1, 0);

                    DraggableItem draggable = slotImages[i].GetComponent<DraggableItem>();
                    if (draggable != null)
                    {
                        draggable.itemName = "";
                    }

                }

            }
            catch (MissingReferenceException)
            {
                continue;
            }
        }
       
           

    }
    public static void ClearAll()
    {
        items.Clear();
        itemSprites.Clear();
        if (instance != null)
        {
            instance.UpdateUI();
        }
    }


}
