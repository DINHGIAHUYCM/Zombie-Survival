using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("UI")]
    public Slider healthBar;
    public GameObject damageVFX;

    [Header("Lose Panel")]
    public GameObject losePanel;

    [Header("Death")]
    public Animator[] animators;
    public float dieDelay = 2f;

    [Header("Damage Flash (Model)")]
    public GameObject modelObject;
    public Color damageColor = Color.red;
    public float flashDuration = 0.1f;

    [Header("Damage Screen Effect")]
    public Image damageImage;
    public Color damageFlashColor = new Color(1f, 0f, 0f, 0.6f);

    [Header("Settings")]
    public float invincibleTime = 0.5f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hitSound;

    private float invincibleTimer;
    private bool isDead;

    private Renderer[] renderers;
    private Color[] originalColors;

    private float screenFlashAlpha;
    private bool isScreenFlashing;

    private static readonly int DieHash =
        Animator.StringToHash("Die");

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;

        UpdateHealthBar();

        if (losePanel != null)
            losePanel.SetActive(false);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (damageImage != null)
        {
            damageImage.color = new Color(
                damageFlashColor.r,
                damageFlashColor.g,
                damageFlashColor.b,
                0f
            );
        }

        if (modelObject != null)
        {
            renderers =
                modelObject.GetComponentsInChildren<Renderer>();

            originalColors =
                new Color[renderers.Length];

            for (int i = 0; i < renderers.Length; i++)
            {
                Material mat = renderers[i].material;

                if (mat.HasProperty("_Color"))
                {
                    originalColors[i] = mat.color;
                }
                else if (mat.HasProperty("_BaseColor"))
                {
                    originalColors[i] = mat.GetColor("_BaseColor");
                }
            }
        }
    }

    void Update()
    {
        if (invincibleTimer > 0)
        {
            invincibleTimer -= Time.deltaTime;
        }

        UpdateDamageScreen();
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        if (invincibleTimer > 0)
            return;

        currentHealth -= damage;

        invincibleTimer = invincibleTime;

        if (currentHealth < 0)
            currentHealth = 0;

        UpdateHealthBar();

        // SOUND
        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }

        // VFX
        if (damageVFX != null)
        {
            Instantiate(damageVFX, transform.position, Quaternion.identity);
        }

        // MODEL FLASH
        if (renderers != null && renderers.Length > 0)
        {
            StopCoroutine(nameof(DamageFlash));
            StartCoroutine(DamageFlash());
        }

        // SCREEN FLASH
        TriggerScreenDamage();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void TriggerScreenDamage()
    {
        if (damageImage == null)
            return;

        screenFlashAlpha = 1f;
        isScreenFlashing = true;
    }

    void UpdateDamageScreen()
    {
        if (damageImage == null || !isScreenFlashing)
            return;

        Color c = damageImage.color;

        c.a = Mathf.Lerp(c.a, screenFlashAlpha, Time.deltaTime * 12f);

        damageImage.color = c;

        screenFlashAlpha = 0f;

        if (c.a < 0.01f)
        {
            c.a = 0f;
            damageImage.color = c;
            isScreenFlashing = false;
        }
    }

    IEnumerator DamageFlash()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Material mat = renderers[i].material;

            if (mat.HasProperty("_Color"))
            {
                mat.color = damageColor;
            }
            else if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", damageColor);
            }
        }

        yield return new WaitForSeconds(flashDuration);

        for (int i = 0; i < renderers.Length; i++)
        {
            Material mat = renderers[i].material;

            if (mat.HasProperty("_Color"))
            {
                mat.color = originalColors[i];
            }
            else if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", originalColors[i]);
            }
        }
    }

    public void HealPercent(float percent)
    {
        if (isDead)
            return;

        float healAmount = maxHealth * (percent / 100f);

        currentHealth += healAmount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.value = currentHealth / maxHealth;
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("Game Over");

        for (int i = 0; i < animators.Length; i++)
        {
            if (animators[i] == null)
                continue;

            animators[i].SetTrigger(DieHash);
        }

        StartCoroutine(ShowLosePanelRoutine());
    }

    IEnumerator ShowLosePanelRoutine()
    {
        yield return new WaitForSeconds(dieDelay);

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMenu(string sceneName)
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneName);
    }

    public float GetHealthPercent()
    {
        return currentHealth / maxHealth;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public bool IsDead()
    {
        return isDead;
    }
}