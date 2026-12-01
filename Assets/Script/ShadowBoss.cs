using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ShadowBoss : MonoBehaviour
{
    public float maxHealth = 100f;
    public float moveSpeed = 2.2f;
    public int contactDamage = 1;


    public float visiableDuration = 4f;
    public float hiddenDuration = 1.5f;
    public Vector2 minBounds = new Vector2(-7f, -4f);
    public Vector2 maxBounds = new Vector2(6f, 0f);

    public Image fadePanel;
    public string finalSceneName = "SampleScene 1";

    private float currentHealth;
    private Transform player;
    private SpriteRenderer spriteRenderer;
    private Collider2D bossCollider;
    private bool isDead = false;
    private bool isVisible = true;

    void Start()
    {
        currentHealth = maxHealth;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        spriteRenderer = GetComponent<SpriteRenderer>();
        bossCollider = GetComponent<Collider2D>();

        StartCoroutine(TeleportRoutine());
    }

    void OnEnable()
    {
        currentHealth = maxHealth;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        spriteRenderer = GetComponent<SpriteRenderer>();
        bossCollider = GetComponent <Collider2D>();

        isVisible = true;
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (bossCollider != null) bossCollider.enabled = true;

        StartCoroutine(TeleportRoutine());
    }
    void Update()
    {
        if (isDead || player == null) return;

        if (isVisible)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
            spriteRenderer.flipX = player.position.x < transform.position.x;
        }
    }

    IEnumerator TeleportRoutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(hiddenDuration);

            isVisible = false;
            spriteRenderer.enabled = false;
            bossCollider.enabled = false;

            yield return new WaitForSeconds(hiddenDuration);

            float randomX = Random.Range(minBounds.x, maxBounds.x);
            float randomY = Random.Range(minBounds.y, maxBounds.y);
            transform.position = new Vector2(randomX, randomY);

            isVisible = true;
            spriteRenderer.enabled = true;
            bossCollider.enabled = true;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isDead || !isVisible) return;

        if (other.gameObject.name == "light")
        {
            FlashLightController fc = player.GetComponent<FlashLightController>();
            float dmg = (fc != null) ? fc.damagePerSecond : 25;

            currentHealth -= dmg * Time.deltaTime;
            spriteRenderer.color = Color.red;

            if (currentHealth <= 0)
            {
                StartCoroutine(DieSequence());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.name == "light")
        {
            spriteRenderer.color = Color.white;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead || !isVisible) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth ph = collision.gameObject.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamge(contactDamage);
            }
        }
    }

    IEnumerator DieSequence()
    {
        isDead = true;
        bossCollider.enabled = false;
        spriteRenderer.enabled = false;

        if (fadePanel != null)
        {
            fadePanel.gameObject.SetActive(true);
            Color c = fadePanel.color;
            float alpha = 0f;

            while (alpha < 1f)
            {
                alpha += Time.deltaTime * 0.8f;
                fadePanel.color = new Color(c.r, c.g, c.b, alpha);
                yield return null;
            }
        }
        SceneManager.LoadScene(finalSceneName);
    }

}
