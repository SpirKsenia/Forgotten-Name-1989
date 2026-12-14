using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class Room1Tutorial : MonoBehaviour
{
    public static Room1Tutorial Instance;

    public GameObject tutorialScreen;
    public TextMeshProUGUI tutorialText;

    public Transform playerTransform;
    public Collider2D flowerCollider;
    public Collider2D doorCollider;
    public float interactDistance = 3.0f;

    private const string MOVE_STEP_TEXT = "Нажмите на пол, чтобы передвигаться по комнате.";
    private const string FIRST_STEP_TEXT = "Некоторые предметы скрыты - подойдите к горшку с цветком и нажмите на него. Найденные вещи появятся в рюкзаке в левом верхнем углу.";
    private const string SECOND_STEP_TEXT = "Чтобы использовать предмет, перетащите его из рюкзака. Чтобы открыть дневник, нажмите на иконку под рюкзаком. Подойдите к двери и нажмите на неё, чтобы выйти.";


    private int step = 0;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("Scene1TutorialDone", 0) == 0)
        {
            step = 0;
            if (tutorialScreen != null) tutorialScreen.SetActive(true);
            if (tutorialText != null) tutorialText.text = MOVE_STEP_TEXT;
        }
        else
        {
            step = 3;
            if (tutorialScreen != null) tutorialScreen.SetActive(false);
        }
    }

    private void Update()
    {
        if (step >= 3 || playerTransform == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            if (Input.touchCount > 0 && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
                return;

            if (step == 0)
            {
                step = 1;
                if (tutorialText != null) tutorialText.text = FIRST_STEP_TEXT;
                return;
            }

            Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D[] hits = Physics2D.RaycastAll(worldPos, Vector2.zero);

            foreach (var hit in hits)
            {
                if (step == 1 && hit.collider == flowerCollider)
                {
                    float distToFlower = Vector2.Distance(playerTransform.position, flowerCollider.transform.position);
                    if (distToFlower <= interactDistance)
                    {
                        OnFlowerInspected();
                    }
                    break;
                }
                else if (step == 2 && hit.collider == doorCollider)
                {
                    float distToDoor = Vector2.Distance(playerTransform.position, doorCollider.transform.position);
                    if (distToDoor <= interactDistance)
                    {
                        FinishTutorial();
                    }
                    break;
                }
            }
        }
    }

    public void OnFlowerInspected()
    {
        if (step == 1 && tutorialScreen != null && tutorialScreen.activeSelf)
        {
            step = 2;
            if (tutorialText != null) tutorialText.text = SECOND_STEP_TEXT;
        }
    }

    public void FinishTutorial()
    {
        step = 3;
        if (tutorialScreen != null) tutorialScreen.SetActive(false);

        PlayerPrefs.SetInt("Scene1TutorialDone", 1);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (step == 2)
        {
            PlayerPrefs.SetInt("Scene1TutorialDone", 1);
            PlayerPrefs.Save();
        }
    }
}
