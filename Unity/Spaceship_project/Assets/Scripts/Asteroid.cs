using UnityEngine;
using UnityEngine.UI;

public class Asteroid : MonoBehaviour
{
    public int health = 1;
    public int scoreValue = 1;
    public Image healthBarFill;
    public GameObject onCollectEffect;

    private int maxHealth;
    private float initialMaxAnchorX;

    void Start()
    {
        maxHealth = health;

        if (healthBarFill != null)
        {
            // Store the starting right-side anchor (usually 1.0)
            initialMaxAnchorX = healthBarFill.rectTransform.anchorMax.x;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (healthBarFill != null && maxHealth > 0)
        {
            float healthPercent = Mathf.Clamp01((float)health / maxHealth);

            // Resize the Sliced image by adjusting its right anchor
            RectTransform fillRect = healthBarFill.rectTransform;
            Vector2 maxAnchor = fillRect.anchorMax;
            maxAnchor.x = initialMaxAnchorX * healthPercent;
            fillRect.anchorMax = maxAnchor;

            // Hide completely at 0 HP so 9-slice borders don't pinch
            healthBarFill.enabled = healthPercent > 0f;
        }

        if (health <= 0)
        {
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddScore(scoreValue);
            }

            Instantiate(onCollectEffect, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
