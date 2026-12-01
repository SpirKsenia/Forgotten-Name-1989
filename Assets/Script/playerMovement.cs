using UnityEngine;
using UnityEngine.EventSystems;

public class playerMovement : MonoBehaviour
{
    private float clickStartTime = 0f;
    private bool wasFlashlightUsed = false;
    public float moveSpeed = 3f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 targetPosition;
    private bool isMovingToTarget = false;
    private Vector2 lastPosition;
    private float stuckTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        targetPosition = rb.position;
        lastPosition = rb.position;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            clickStartTime = Time.time;
            wasFlashlightUsed = false;
        }

        if (FlashLightController.isUserFlashlight)
        {
            wasFlashlightUsed = true;
            isMovingToTarget = false;
            animator.SetBool("IsWalking", false);
            return;
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (!wasFlashlightUsed && (Time.time - clickStartTime < 0.35f))
            {
                if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject())
                {
                    Vector2 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    targetPosition = touchPos;
                    isMovingToTarget = true;
                    stuckTimer = 0f;
                }
            }
        }

        Vector2 direction = targetPosition - rb.position;

        if (direction.magnitude <= 0.15f)
        {
            isMovingToTarget = false;
        }

        animator.SetBool("IsWalking", isMovingToTarget);

        if (isMovingToTarget)
        {
            if (direction.x < -0.05f)
            {
                spriteRenderer.flipX = true;
            }
            else if (direction.x > 0.05f)
            {
                spriteRenderer.flipX = false;
            }
        }
    }

    void FixedUpdate()
    {
        if (isMovingToTarget)
        {
            Vector2 newPos = Vector2.MoveTowards(rb.position, targetPosition, moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);

            if (Vector2.Distance(rb.position, lastPosition) < 0.005f)
            {
                stuckTimer += Time.fixedDeltaTime;
                if (stuckTimer > 0.05f)
                {
                    isMovingToTarget = false;
                }
            }
            else
            {
                stuckTimer = 0f;
            }

            lastPosition = rb.position;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        isMovingToTarget = false;
    }
}
