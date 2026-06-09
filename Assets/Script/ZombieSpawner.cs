using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Pool")]
    public string zombiePoolTag = "Zombie";
    public string bossPoolTag = "BossZombie";

    [Header("Player")]
    public Transform player;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Distance")]
    public float activeDistance = 35f;

    [Header("Match")]
    public float matchDuration = 180f;

    [Header("Population")]
    public int normalZombieTarget = 499;

    [Header("Music")]
public GameObject normalMusic;
public GameObject bossMusic;

    [Header("UI")]
    public GameObject winPanel;

    private int totalSpawned;
    private bool bossSpawned;
    private bool gameFinished;

    private float timer;

    private GameObject currentBoss;

    void Start()
    {

        if (normalMusic != null)
    normalMusic.SetActive(true);

if (bossMusic != null)
    bossMusic.SetActive(false);
    
        if (player == null)
        {
            GameObject p =
                GameObject.FindGameObjectWithTag("Player");

            if (p != null)
                player = p.transform;
        }

        timer = matchDuration;

        if (winPanel != null)
            winPanel.SetActive(false);

        StartCoroutine(SpawnRoutine());
    }

    void Update()
    {
        if (gameFinished)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            StopAllCoroutines();
        }

        if (!bossSpawned &&
            LevelUp.CurrentLevel >= 9)
        {
            SpawnBoss();
        }

        CheckWinCondition();
    }

    IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(1f);

        while (timer > 0f)
        {
            SpawnWave();

            yield return new WaitForSeconds(1f);
        }
    }

    void SpawnWave()
    {
        if (player == null)
            return;

        if (totalSpawned >= normalZombieTarget)
            return;

        float progress =
            1f - (timer / matchDuration);

        int amount =
            Mathf.RoundToInt(
                Mathf.Lerp(2, 12, progress));

        foreach (Transform point in spawnPoints)
        {
            if (point == null)
                continue;

            float dist =
                Vector3.Distance(
                    player.position,
                    point.position);

            if (dist > activeDistance)
                continue;

            int localSpawn =
                Mathf.Max(1, amount / 2);

            for (int i = 0;
                 i < localSpawn;
                 i++)
            {
                SpawnZombie(point);
            }
        }
    }

    void SpawnZombie(Transform spawnPoint)
    {
        if (totalSpawned >= normalZombieTarget)
            return;

        Vector3 offset =
            new Vector3(
                Random.Range(-4f, 4f),
                0f,
                Random.Range(-4f, 4f));

        Vector3 spawnPos =
            spawnPoint.position + offset;

        if (NavMesh.SamplePosition(
            spawnPos,
            out NavMeshHit hit,
            5f,
            NavMesh.AllAreas))
        {
            GameObject zombie =
                ObjectPool.Instance.SpawnFromPool(
                    zombiePoolTag,
                    hit.position,
                    Quaternion.identity);

            if (zombie == null)
                return;

            NavMeshAgent agent =
                zombie.GetComponent<NavMeshAgent>();

            if (agent != null)
            {
                agent.Warp(hit.position);
                agent.isStopped = false;
            }

            totalSpawned++;
        }
    }

void SpawnBoss()
{
    bossSpawned = true;

    if (normalMusic != null)
        normalMusic.SetActive(false);

    if (bossMusic != null)
        bossMusic.SetActive(true);

    Transform point =
        GetFarthestSpawnPoint();

    if (point == null)
        return;

    currentBoss =
        ObjectPool.Instance.SpawnFromPool(
            bossPoolTag,
            point.position,
            Quaternion.identity);

    if (currentBoss == null)
        return;

    NavMeshAgent agent =
        currentBoss.GetComponent<NavMeshAgent>();

    if (agent != null)
    {
        agent.enabled = false;
        agent.enabled = true;

        agent.Warp(point.position);
        agent.isStopped = false;
    }

    Debug.Log("GIANT ZOMBIE SPAWNED");
}

    Transform GetFarthestSpawnPoint()
    {
        Transform best = null;
        float farthest = 0f;

        foreach (Transform point in spawnPoints)
        {
            if (point == null)
                continue;

            float dist =
                Vector3.Distance(
                    player.position,
                    point.position);

            if (dist > farthest)
            {
                farthest = dist;
                best = point;
            }
        }

        return best;
    }

    void CheckWinCondition()
    {
        if (!bossSpawned)
            return;

        if (totalSpawned < normalZombieTarget)
            return;

        GameObject[] zombies =
            GameObject.FindGameObjectsWithTag(
                "Zombie");

        int aliveNormal = 0;

        foreach (GameObject z in zombies)
        {
            if (z.activeInHierarchy)
                aliveNormal++;
        }

        bool bossAlive =
            currentBoss != null &&
            currentBoss.activeInHierarchy;

        if (aliveNormal == 0 &&
            !bossAlive)
        {
            gameFinished = true;

            if (winPanel != null)
                winPanel.SetActive(true);

            Time.timeScale = 0f;

            Debug.Log("YOU WIN");
        }
    }

    void OnDrawGizmosSelected()
    {
        if (spawnPoints == null)
            return;

        Gizmos.color = Color.red;

        foreach (Transform point in spawnPoints)
        {
            if (point == null)
                continue;

            Gizmos.DrawWireSphere(
                point.position,
                activeDistance);
        }
    }
}