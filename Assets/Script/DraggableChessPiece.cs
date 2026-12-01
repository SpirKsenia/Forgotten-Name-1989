using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class DraggableChessPiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string pieceID;

    [HideInInspector] public Transform originalParent;
    [HideInInspector] public Vector2 originalPosition;
    [HideInInspector] public bool isPlacedCorrectly = false;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas parentCanvas;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isPlacedCorrectly) return;

        originalParent = transform.parent;
        originalPosition = rectTransform.anchoredPosition;

        transform.SetParent(parentCanvas.transform);
        canvasGroup.blocksRaycasts = false;
        
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isPlacedCorrectly) return;
        rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isPlacedCorrectly) return;

        canvasGroup.blocksRaycasts = true;

        ChessBoardSlot[] allSlots = FindObjectsByType<ChessBoardSlot>(FindObjectsSortMode.None);
        foreach (var slot in allSlots)
        {
            if (slot.isOccupied) continue;

            float distance = Vector2.Distance(rectTransform.position, slot.transform.position);
            if (distance < 60f)
            {
                if (slot.TryPlacePiece(this))
                {
                    return;
                }
            }
        }


        transform.SetParent(originalParent);
        rectTransform.anchoredPosition = originalPosition;
        
    }
}
