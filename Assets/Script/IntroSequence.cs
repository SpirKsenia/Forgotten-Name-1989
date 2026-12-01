using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class IntroSequence : MonoBehaviour
{
    public TextMeshProUGUI storyText;
    public CanvasGroup textCanvasGroup;

    [TextArea(3, 6)]
    public List<string> slides = new List<string>()
    {
        "Обычный день. Ты открываешь глаза и встаешь с кровати",
        "Но что-то тебе не дает покоя. Как-будто что-то не так...",
        "Чтобы понять, что случилось, исследуй комнаты и найди 5 воспоминаний.",
        "Управление:\nКороткое нажатие на пол — идти.\n\nНажатие на предметы — осмотреть, добавить в дневник воспоминаний или забрать в рюкзак.\n\nДля взаимодействия интерьера и предметов нужно зажать иконку в рюкзаке и перетащить на нужный предмет(комнату)",
        "Инструкция к фонарику: зажми палец на экране, чтобы включить свет(батарея имеет свойство разряжаться). \nДля управления направлением луча води пальцем по экрану"
    };


    public float fadeDuration = 0.8f;       
    public string firstRoomScene = "SampleScene";

    private int currentSlide = 0;
    private bool isTransitioning = false;

    void Start()
    {
        if (slides.Count > 0 && storyText != null)
        {
            storyText.text = slides[0];
            StartCoroutine(FadeText(0f, 1f));
        }

    }

    
    void Update()
    {
        if (!isTransitioning && (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))) {
    
            StartCoroutine(SwitchToNextSlide());
        }
    }

    private IEnumerator SwitchToNextSlide()
    {
        isTransitioning = true;
        yield return StartCoroutine(FadeText(1f, 0f));
        currentSlide++;

        if (currentSlide < slides.Count)
        {
            storyText.text = slides[currentSlide];
            yield return StartCoroutine(FadeText(0f, 1f));
            isTransitioning = false;
        }
        else
        {
            SceneManager.LoadScene(firstRoomScene);
        }
 
    }

   

    private IEnumerator FadeText(float from, float to)
    {
        if (textCanvasGroup == null) yield break;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            textCanvasGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }
        textCanvasGroup.alpha = to;
    }

}
