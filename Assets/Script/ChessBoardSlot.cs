using UnityEngine;
using UnityEngine.EventSystems;

public class ChessBoardSlot : MonoBehaviour
{
    public string requiredPieceID;
    public ChessPuzzleController puzzleController;

    public bool isOccupied = false;

    public void OnDrop(PointerEventData eventData)
    {
        DraggableChessPiece piece = eventData.pointerDrag?.GetComponent<DraggableChessPiece>();

        if (piece != null)
        {
            TryPlacePiece(piece);
        }
    }
            
     public bool TryPlacePiece(DraggableChessPiece piece)
     {
        if (isOccupied) return false;

        if (piece.pieceID.Trim().ToLower() == requiredPieceID.Trim().ToLower())
        {
            isOccupied = true;
            piece.isPlacedCorrectly = true;

            piece.transform.SetParent(transform);

            RectTransform pieceRect = piece.GetComponent<RectTransform>();
            pieceRect.anchorMin = new Vector2(0.5f, 0.5f);
            pieceRect.anchorMax = new Vector2(0.5f, 0.5f);
            pieceRect.pivot = new Vector2(0.5f, 0.5f);
            pieceRect.anchoredPosition = Vector2.zero;

            if (puzzleController != null)
            {
                puzzleController.OnPiecePlacedCorrectly();
            }
            return true;
        }
        return false;
            
     
     }

    
    void Update()
    {
        
    }
}
