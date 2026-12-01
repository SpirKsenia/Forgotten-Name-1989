using UnityEngine;
using System.Collections.Generic;

public class ChessPuzzleController : MonoBehaviour
{
    public string winPhrase = "Кажется, я слышал какой-то звук со стороны двери...";
    public float phraseDuration = 3f;

    public void OnPieceOlacedCorrectly()
    {
        currentPlacedCount++;

        if (currentPlacedCount >= totalPicesToPlace)
        {
            if (targetDoor != null)
            {
                targetDoor.UnlockedDoor();
            }

            if (DiaryManager.instance != null && !string.IsNullOrEmpty(winPhrase))
            {
                DiaryManager.instance.ShowPhrase(winPhrase, phraseDuration);
            }
            Invoke(nameof(ClosePuzzleWindow), 1f);
        }
    }

    [System.Serializable]
    public class InventoryPieceEntry
    {
        public string itemNameInInventory;
        public GameObject iconInPiecesTray;
       
        
    }

    public static HashSet<string> transferredPieces = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic()
    {
        transferredPieces.Clear();
    }


    public InventoryPieceEntry[] foundPicesFromInventory;

    public int totalPicesToPlace = 10;
    private int currentPlacedCount = 0;

    public PuzzleDoor targetDoor;

    
    void OnEnable()
    {
        TransferFoundPiecesToTray();
        
    }

    public void TransferFoundPiecesToTray()
    {
        if (foundPicesFromInventory == null) return;

        foreach (var entry in foundPicesFromInventory)
        {
            if (string.IsNullOrEmpty(entry.itemNameInInventory)) continue;

            if (transferredPieces.Contains(entry.itemNameInInventory))
            {
                if (entry.iconInPiecesTray != null)
                {
                    entry.iconInPiecesTray.SetActive(true);
                }
                continue;
            }
            
            
            if (CheckInventoryForItem(entry.itemNameInInventory))
            {
                transferredPieces.Add(entry.itemNameInInventory);

                if (entry.iconInPiecesTray != null)
                {
                    entry.iconInPiecesTray.SetActive(true);
                }
                RemoveItemFromInventory(entry.itemNameInInventory);

            }
        }
    }
    public void OnPiecePlacedCorrectly()
    {
        currentPlacedCount++;

        if (currentPlacedCount >= totalPicesToPlace)
        {
            if (targetDoor != null)
            {
                targetDoor.UnlockedDoor();
            }
            Invoke(nameof(ClosePuzzleWindow), 1f);
        }
    }
    public void ClosePuzzleWindow()
    {
        gameObject.SetActive(false);
    }


    private bool CheckInventoryForItem(string itemName)
    {
        return InventoryManager.items != null && InventoryManager.items.Contains(itemName);
    }

    private void RemoveItemFromInventory(string itemName)
    {
        if (InventoryManager.instance != null)
        {
            InventoryManager.instance.RemoveItem(itemName);
        }
    }
}
