using UnityEngine;
using UnityEngine.EventSystems;

public class OpenChessBoard : MonoBehaviour
{
    public GameObject chessPuzzleWindow;

    public float interactDistance = 2.2f;
    public Transform player;

    void OnMouseDown()
    { 
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        if (player != null && interactDistance >0f)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist > interactDistance)
            {
                return;
            }

            if (chessPuzzleWindow != null)
            {
                chessPuzzleWindow.SetActive(true);
            }
        }
    }
       
}
