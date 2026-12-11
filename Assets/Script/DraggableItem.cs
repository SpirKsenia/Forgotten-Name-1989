using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public static bool isDraggingItem = false;
    private Vector2 originalSizeDelta;
    [HideInInspector]
    public string itemName;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas canvas;
    private Image image;

    private Transform originalParent;
    private Vector3 originalLocalPosition;
    private bool isDragging = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (image == null || image.sprite == null)
            return;

        canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = transform.root.GetComponentInChildren<Canvas>();
        if (canvas == null) return;

        isDragging = true;
        originalParent = transform.parent;
        originalLocalPosition = rectTransform.localPosition;

        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();

        originalSizeDelta = rectTransform.sizeDelta;
        if (image != null && image.sprite != null)
        {
            image.preserveAspect = true;
            rectTransform.sizeDelta = new Vector2(120f, 120f);
        }

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.8f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || canvas == null)
            return;

        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (canvasGroup != null) canvasGroup.blocksRaycasts = true;
        isDragging = false;

        CheckDropOnWorldObject(eventData.position);

        if (originalParent != null)
        {
            transform.SetParent(originalParent, true);
            rectTransform.localPosition = originalLocalPosition;
            rectTransform.sizeDelta = originalSizeDelta;
        }
       
        canvasGroup.alpha = 1f;
    }

    private void CheckDropOnWorldObject(Vector2 screenPosition)
    {
        Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D[] hitColliders = Physics2D.OverlapPointAll(worldPoint);

        if (itemName.Trim() == "glasses")
        {
            foreach (Collider2D hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Player")) {
                    if (GlassesVisionManager.Instance != null)
                    {
                        GlassesVisionManager.Instance.PutOnGlasses();

                        if (InventoryManager.instance != null && InventoryManager.instance.inventoryWindow != null)
                        {
                            InventoryManager.instance.inventoryWindow.SetActive(false);
                        }
                    }
                    return;
                }
            }
            return;
        }



        foreach (Collider2D hitCollider in hitColliders)
        {
            ItemReceiver receiver = hitCollider.GetComponent<ItemReceiver>();
            if (receiver != null)
            {
                if (receiver.requiredItemName.Trim() == itemName.Trim())
                {
                    receiver.UseItem();
                    if (receiver.consumeItem)
                    {
                        InventoryManager.instance.RemoveItem(itemName);
                    }
                }
                return;
            }
        }
    

        if (itemName =="glasses")
        {
            if (GlassesVisionManager.Instance != null)
            {
                GlassesVisionManager.Instance.PutOnGlasses();

                if (InventoryManager.instance != null && InventoryManager.instance.inventoryWindow != null)
                {
                    InventoryManager.instance.inventoryWindow.SetActive(false);
                }
            }
        }
    }
}
