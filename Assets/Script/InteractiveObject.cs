using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class InteractiveObject : MonoBehaviour
{
    [Header("Основные настройки")]
    public bool isDoor =  false;
    public string nextSceneName = "Room2";
    public float interactDistance = 1.8f;

    [Header("Реплики")]
    [TextArea(2, 4)]
    public string replicaText = "Напольные часы, давно не работают";
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueTextUi;

    private Transform playerTransform;
    private Collider2D objectCollider;


    void Start()
    {
        objectCollider = GetComponent<Collider2D>();
        GameObject playerObj = GameObject.Find("player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        if (dialoguePanel != null && dialoguePanel.activeSelf && playerTransform != null)
        {
            if (Vector2.Distance(playerTransform.position, transform.position) > interactDistance + 0.5f)
            {
                dialoguePanel.SetActive(false);
            }
        }

        if (Input.GetMouseButton(0))
        {
            if (dialoguePanel != null && dialoguePanel.activeSelf)
            {
                dialoguePanel.SetActive(false);
                return;
            }
            Vector2 touchWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (objectCollider != null && objectCollider.OverlapPoint(touchWorldPos))
            {
               Interact();
            }
        }
    }

    void Interact()
    {
        if (playerTransform == null) return;

        float distance = Vector2.Distance(playerTransform.position, transform.position);

        if (distance <= interactDistance)
        {
            if (isDoor)
            {
                SceneManager.LoadScene(nextSceneName);

            }
            else if (dialoguePanel != null && dialogueTextUi != null)
            {
                dialogueTextUi.text = replicaText;
                dialoguePanel.SetActive(true);
            }
        }
        
        
    }

}