using UnityEngine;
using System.Collections;

public class ZombieHealth : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 50f;

    [Header("Animator")]
    public Animator animator;

    [Header("VFX")]
    public ParticleSystem hitParticle;

    [Header("Reward")]
    public float expSpawnHeight = 0.5f;

    [Header("Death Effect")]
    public Material deathMaterial;

    private float currentHealth;
    private bool isDead;

    private Renderer[] renderers;
    private ZombieAI zombieAI;
    private Collider zombieCollider;

    private Material[][] originalMaterials;

    private static readonly int HitHash =
        Animator.StringToHash("Hit");

    private static readonly int DeadHash =
        Animator.StringToHash("Dead");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        zombieAI = GetComponent<ZombieAI>();
        zombieCollider = GetComponent<Collider>();

        renderers =
            GetComponentsInChildren<Renderer>();

        // Lưu material gốc
        originalMaterials =
            new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] mats =
                renderers[i].materials;

            originalMaterials[i] =
                new Material[mats.Length];

            for (int j = 0; j < mats.Length; j++)
            {
                originalMaterials[i][j] =
                    mats[j];
            }
        }
    }

    private void OnEnable()
    {
        StopAllCoroutines();

        currentHealth = maxHealth;
        isDead = false;

        if (zombieAI != null)
            zombieAI.enabled = true;

        if (zombieCollider != null)
            zombieCollider.enabled = true;

        RestoreOriginalMaterials();
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (hitParticle != null)
            hitParticle.Play();

        if (animator != null)
        {
            animator.ResetTrigger(DeadHash);
            animator.SetTrigger(HitHash);
        }

        if (currentHealth <= 0f)
        {
            StartCoroutine(Die());
        }
    }

    private IEnumerator Die()
    {
        if (isDead)
            yield break;

        isDead = true;

        // Spawn EXP
        if (ExpPool.Instance != null)
        {
            ExpPool.Instance.Spawn(
                transform.position +
                Vector3.up * expSpawnHeight
            );
        }

        if (zombieAI != null)
            zombieAI.enabled = false;

        if (zombieCollider != null)
            zombieCollider.enabled = false;

        if (animator != null)
        {
            animator.ResetTrigger(HitHash);
            animator.SetTrigger(DeadHash);
        }

        // Chờ animation chết
        yield return new WaitForSeconds(2f);

        // Đổi material hiệu ứng
        ApplyDeathMaterial();

        // Hiển thị hiệu ứng
        yield return new WaitForSeconds(1f);

        gameObject.SetActive(false);
    }

    private void ApplyDeathMaterial()
    {
        if (deathMaterial == null)
            return;

        foreach (Renderer r in renderers)
        {
            Material[] mats =
                new Material[r.materials.Length];

            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = deathMaterial;
            }

            r.materials = mats;
        }
    }

    private void RestoreOriginalMaterials()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].materials =
                originalMaterials[i];
        }
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetHealthPercent()
    {
        return currentHealth / maxHealth;
    }
}