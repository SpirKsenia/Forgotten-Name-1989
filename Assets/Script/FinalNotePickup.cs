using UnityEngine;

public class FinalNotePickup : MonoBehaviour
{
    public float interactDistance = 2.5f;
    private Transform playertransform;
    private Collider2D noteCollider;

    void Start()
    {
        noteCollider = GetComponent<Collider2D>();
        GameObject playerObj = GameObject.Find("player");
        if (playerObj == null) playerObj = GameObject.FindGameObjectWithTag("player");
        if (playerObj != null) playertransform = playerObj.transform;
    }
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (noteCollider == null || Camera.main == null) return;

            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (noteCollider.OverlapPoint(touchPos))
            {
                if (EndingSequence.Instance != null)
                {
                    EndingSequence.Instance.TriggerFinalEnding();
                    GetComponent<SpriteRenderer>().enabled = false;
                    noteCollider.enabled = false;
                }
            }
        }
    }
}
