using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public TMP_Text healthText;
    public float invincibilityTime = 1.5f;

    private int currentHealth;
    private float invincibilityTimer = 0f;
    private SpriteRenderer spriteRenderer;
    private bool isInvincible = false;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (healthText != null )
        {
            spriteRenderer.enabled = true;
            SetAlpha(1f);
        }
        if (healthText !=null)
        {
            healthText.gameObject.SetActive(false);
        }
    }

    
    void Update()
    {
        if (invincibilityTime >0)
        {
            invincibilityTimer -= Time.deltaTime;

            float alpha = Mathf.PingPong(Time.time * 10f, 0.7f) + 0.3f;
            SetAlpha(alpha);

            if (invincibilityTimer <= 0f)
            {
                isInvincible = false;
                SetAlpha(1f);
            }
        }
    }

    public void TakeDamge(int damage)
    {
        if (isInvincible) return;

        currentHealth -= damage;
        isInvincible = true;
        invincibilityTimer = invincibilityTime;
        

        if (healthText != null)
        {
            healthText.gameObject.SetActive(true);
            healthText.text = "HP: " + currentHealth;
        }

        if (currentHealth <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = alpha;
            spriteRenderer.color = c;
        }
    }
}
