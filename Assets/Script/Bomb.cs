using UnityEngine;
using TMPro;
using System.Collections;

public class Bomb : MonoBehaviour
{
    public static Bomb Instance;

    [Header("Cooldown")]
    public float cooldown = 10f;

    [Header("UI")]
    public GameObject cooldownCover;
    public TMP_Text cooldownText;

    [Header("Damage")]
    public float damage = 100f;
    public float blastRadius = 6f;

    [Header("Search")]
    public float searchRadius = 20f;

    [Header("VFX")]
    public ParticleSystem explosionVFX;

    private bool isCoolingDown;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (cooldownCover != null)
            cooldownCover.SetActive(false);

        if (cooldownText != null)
            cooldownText.text = "";
    }

    public void ThrowBoom()
    {
        if (isCoolingDown)
            return;

        GameObject nearestEnemy = FindNearestEnemy();

        if (nearestEnemy == null)
        {
            Debug.Log("No Enemy Found");
            return;
        }

        Explode(nearestEnemy.transform.position);

        StartCoroutine(CooldownRoutine());
    }

    IEnumerator CooldownRoutine()
    {
        isCoolingDown = true;

        if (cooldownCover != null)
            cooldownCover.SetActive(true);

        float timer = cooldown;

        while (timer > 0)
        {
            if (cooldownText != null)
            {
                cooldownText.text =
                    Mathf.CeilToInt(timer).ToString();
            }

            yield return new WaitForSeconds(1f);

            timer--;
        }

        if (cooldownText != null)
            cooldownText.text = "";

        if (cooldownCover != null)
            cooldownCover.SetActive(false);

        isCoolingDown = false;
    }

    private GameObject FindNearestEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Zombie");

        GameObject nearest = null;
        float minDistance = Mathf.Infinity;

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return null;

        Vector3 playerPos =
            player.transform.position;

        foreach (GameObject enemy in enemies)
        {
            if (!enemy.activeInHierarchy)
                continue;

            float dist =
                Vector3.Distance(
                    playerPos,
                    enemy.transform.position);

            if (dist < minDistance &&
                dist <= searchRadius)
            {
                minDistance = dist;
                nearest = enemy;
            }
        }

        return nearest;
    }

    private void Explode(Vector3 center)
    {
        if (explosionVFX != null)
        {
            ParticleSystem vfx =
                Instantiate(
                    explosionVFX,
                    center,
                    Quaternion.identity);

            Destroy(
                vfx.gameObject,
                3f);
        }

        Collider[] hits =
            Physics.OverlapSphere(
                center,
                blastRadius);

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Zombie"))
                continue;

            ZombieHealth zombie =
                hit.GetComponent<ZombieHealth>();

            if (zombie == null)
                continue;

            float distance =
                Vector3.Distance(
                    center,
                    hit.transform.position);

            float multiplier =
                1f - (distance / blastRadius);

            multiplier =
                Mathf.Clamp01(multiplier);

            zombie.TakeDamage(
                damage * multiplier);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            blastRadius);
    }
}