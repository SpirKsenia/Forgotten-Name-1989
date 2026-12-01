using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class FlashLightController : MonoBehaviour
{
    public static bool isUserFlashlight = false;
    public GameObject lightBeam;
    public TMP_Text batteryText;
    public TMP_Text healthText;
    public GameObject bossObject;


    public float battery = 100f;
    public float drainRate = 8f;
    public float damagePerSecond = 25f;
    public float holdDelay = 0.35f;
    public float flashlightOffest = 0.5f;
    public float beamOffest = 1.6f;
    public float spriteAngleOffest = 0f;
    public float beamAngleOffest = 180f;

    private Transform heldFlashlight;
    private bool hasFlashlight = false;
    private bool isLightOn = false;
    private float holdTimer = 0f;
    private Camera mainCam;
    private Vector2 lookDirection = Vector2.right;

    void Start()
    {
        isUserFlashlight = false;
        mainCam = Camera.main;

        if (lightBeam != null) lightBeam.SetActive(false);
        if (batteryText != null) batteryText.gameObject.SetActive(false);

        if (bossObject != null) bossObject.SetActive(false);
           
        
    }

    
    void Update()
    {
        if (!hasFlashlight) return;

        HandleAiming();
        UpdateFlashlightAndBeamTransform();

        if (isLightOn)
        {
            battery -= drainRate * Time.deltaTime;

            if (battery <= 0)
            {
                battery = 0;
                SetLightState(false);
                UpdateBatteryUI();
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                return;
            }
            UpdateBatteryUI();
        }
    }

    void HandleAiming()
    {
        bool isPressing = false;

        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    continue;
                }

                Vector3 worldPos = mainCam.ScreenToWorldPoint(touch.position);
                lookDirection = ((Vector2)worldPos - (Vector2)transform.position).normalized;
                isPressing = true;
                break;
            }
        }
        else if (Input.mousePresent)
        {
            Vector3 worldPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
            lookDirection = ((Vector2)worldPos - (Vector2)transform.position).normalized;

            if (Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space))
            {
                if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject())
                {
                    isPressing = true;
                }
            }
        }
        if (isPressing && battery > 0)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdDelay && !isLightOn)
            {
                SetLightState(true);
            }

            isUserFlashlight = isLightOn;

        }
        else
        {
            holdTimer = 0f;
            isUserFlashlight = false;
            if (isLightOn)
            {
                SetLightState(false);
            }
        }
        
    }
    void SetLightState(bool state)
    {
            isLightOn = state;
            if (lightBeam != null) lightBeam.SetActive(isLightOn);
    }

    void UpdateFlashlightAndBeamTransform()
    {
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;

        if (heldFlashlight != null)
        {
            heldFlashlight.position = transform.position + (Vector3)(lookDirection * flashlightOffest);
            heldFlashlight.rotation = Quaternion.Euler(0, 0, angle + spriteAngleOffest);

        }

        if (lightBeam != null)
        {
            lightBeam.transform.position = transform.position + (Vector3)(lookDirection * beamOffest);
            lightBeam.transform.rotation = Quaternion.Euler(0, 0, angle +180f);
        }
    }

    void UpdateBatteryUI()
    {
        if (batteryText != null)
        {
            batteryText.text = "Заряд: " + Mathf.CeilToInt(battery) + "%";
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "flashlight" && !hasFlashlight)
        {
            hasFlashlight = true;
            heldFlashlight = other.transform;

            Collider2D col = heldFlashlight.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            heldFlashlight.SetParent(transform);

            SpriteRenderer sr = heldFlashlight.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = 8;

            if (batteryText != null)
            {
                batteryText.gameObject.SetActive(true);
                UpdateBatteryUI();
            }

            if (bossObject != null)
            {
               bossObject.SetActive(true);
            }

            if (healthText != null)
            {
                healthText.gameObject.SetActive(true);
                healthText.text = "HP: 3";
            }

        }
    }



}
