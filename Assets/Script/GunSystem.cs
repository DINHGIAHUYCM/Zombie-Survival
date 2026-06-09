using UnityEngine;
using System.Collections;
using TMPro;

public class GunSystem : MonoBehaviour
{
    public enum WeaponType
    {
        SMG,
        Shotgun,
        Flamethrower
    }

    [Header("Weapon")]
    public WeaponType currentWeapon;

    [Header("Weapon Models")]
    public GameObject smgObject;
    public GameObject shotgunObject;
    public GameObject flamethrowerObject;



    [Header("Bullet Prefabs")]
    public GameObject smgBulletPrefab;
    public GameObject shotgunBulletPrefab;
    public GameObject flamethrowerBulletPrefab;

[Header("Soldier Fire Effects")]
public GameObject[] fireObjects; // 10 hiệu ứng bắn

[Header("Soldier Muzzles")]
public Transform[] muzzlePoints; // 10 điểm bắn

    [Header("UI")]
    public TMP_Text weaponLevelText;

    [Header("SMG")]
    public float smgDamage = 10f;
    public float smgSpeed = 50f;
    public float smgFireRate = 0.15f;

    [Header("Shotgun")]
    public float shotgunDamage = 20f;
    public float shotgunSpeed = 60f;
    public float shotgunFireRate = 1f;

    [Header("Flamethrower")]
    public float flameDamage = 5f;
    public float flameSpeed = 25f;
    public float flameFireRate = 0.1f;
    public float flameRange = 15f;

Coroutine[] fireRoutines;
    [Header("References")]
    public PlayerController playerController;

    Coroutine fireRoutine;

    int currentMuzzleIndex = 0;

    [Header("Audio")]
public AudioSource audioSource;

public AudioClip smgShootSFX;
public AudioClip shotgunShootSFX;
public AudioClip flamethrowerShootSFX;

[HideInInspector] public int smgLevel = 1;
[HideInInspector] public int shotgunLevel = 1;
[HideInInspector] public int flameLevel = 1;

void Start()
{
    UpdateWeaponVisual();
    UpdateLevelUI();

    fireRoutines = new Coroutine[fireObjects != null ? fireObjects.Length : 0];

    StartCoroutine(AutoFire()); // <<< THIẾU DÒNG NÀY
}

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            UpgradeAllWeapons();
        }
    }

public void UpgradeSMG()
{
    smgLevel = Mathf.Clamp(smgLevel + 1, 1, 3);
    UpdateLevelUI();
}

Transform GetNextValidMuzzle(out int muzzleIndex)
{
    muzzleIndex = -1;

    if (muzzlePoints == null || muzzlePoints.Length == 0)
        return null;

    int count = muzzlePoints.Length;

    for (int i = 0; i < count; i++)
    {
        int idx = (currentMuzzleIndex + i) % count;

        Transform muzzle = muzzlePoints[idx];

        if (muzzle == null)
            continue;

        if (!muzzle.gameObject.activeInHierarchy)
            continue;

        currentMuzzleIndex = (idx + 1) % count;

        muzzleIndex = idx;
        return muzzle;
    }

    return null;
}

void PlayShootSound()
{
    if (audioSource == null)
        return;

    switch (currentWeapon)
    {
        case WeaponType.SMG:
            if (smgShootSFX != null)
                audioSource.PlayOneShot(smgShootSFX);
            break;

        case WeaponType.Shotgun:
            if (shotgunShootSFX != null)
                audioSource.PlayOneShot(shotgunShootSFX);
            break;

        case WeaponType.Flamethrower:
            if (flamethrowerShootSFX != null)
                audioSource.PlayOneShot(flamethrowerShootSFX);
            break;
    }
}
public void UpgradeShotgun()
{
    shotgunLevel = Mathf.Clamp(shotgunLevel + 1, 1, 3);
    UpdateLevelUI();
}

public void UpgradeFlamethrower()
{
    flameLevel = Mathf.Clamp(flameLevel + 1, 1, 3);
    UpdateLevelUI();
}
    void UpgradeAllWeapons()
    {
        smgLevel = Mathf.Clamp(smgLevel + 1, 1, 3);
        shotgunLevel = Mathf.Clamp(shotgunLevel + 1, 1, 3);
        flameLevel = Mathf.Clamp(flameLevel + 1, 1, 3);

        UpdateLevelUI();
    }

void UpdateLevelUI()
{
    if (weaponLevelText == null)
        return;

    int level = 1;

    switch (currentWeapon)
    {
        case WeaponType.SMG:
            level = smgLevel;
            break;

        case WeaponType.Shotgun:
            level = shotgunLevel;
            break;

        case WeaponType.Flamethrower:
            level = flameLevel;
            break;
    }

    weaponLevelText.text = level.ToString();
}

    IEnumerator AutoFire()
    {
        while (true)
        {
            switch (currentWeapon)
            {
                case WeaponType.SMG:
                    FireSMG();
                    yield return new WaitForSeconds(smgFireRate);
                    break;

                case WeaponType.Shotgun:
                    FireShotgun();
                    yield return new WaitForSeconds(shotgunFireRate);
                    break;

                case WeaponType.Flamethrower:
                    FireFlamethrower();
                    yield return new WaitForSeconds(flameFireRate);
                    break;
            }
        }
    }

    Vector3 GetDir(Transform muzzle, Vector3 targetPos)
{
    targetPos.y = muzzle.position.y;
    return (targetPos - muzzle.position).normalized;
}
void PlayFireEffects(int muzzleIndex, float duration = 0.05f)
{
    if (fireObjects == null || fireObjects.Length == 0)
        return;

    if (muzzleIndex < 0 || muzzleIndex >= fireObjects.Length)
        return;

    GameObject fire = fireObjects[muzzleIndex];

    if (fire == null)
        return;

    if (fireRoutines == null || fireRoutines.Length == 0)
        return;

    if (fireRoutines[muzzleIndex] != null)
        StopCoroutine(fireRoutines[muzzleIndex]);

    fireRoutines[muzzleIndex] =
        StartCoroutine(FireRoutine(muzzleIndex, fire, duration));
}
IEnumerator FireRoutine(int index, GameObject fire, float duration)
{
    fire.SetActive(true);

    ParticleSystem ps = fire.GetComponentInChildren<ParticleSystem>();

    if (ps != null)
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.Play();
    }

    yield return new WaitForSeconds(duration);

    fire.SetActive(false);

    fireRoutines[index] = null;
}
void SetFireEffects(bool state)
{
    if (fireObjects == null)
        return;

    for (int i = 0; i < fireObjects.Length; i++)
    {
        if (fireObjects[i] != null)
            fireObjects[i].SetActive(state);
    }
}

    void FireSMG()
{
    Transform target = FindNearestZombie(20f);
    if (target == null) return;

    int muzzleIndex;
    Transform muzzle = GetNextValidMuzzle(out muzzleIndex);

    if (muzzle == null)
        return;

    PlayFireEffects(muzzleIndex, 1f);

    int burstCount = 1;
    float dmg = smgDamage;

    if (smgLevel == 2)
        burstCount = 3;
    else if (smgLevel == 3)
    {
        burstCount = 5;
        dmg += 5f;
    }

    Vector3 dir = GetDir(muzzle, target.position);

    for (int i = 0; i < burstCount; i++)
    {
        float spread = Random.Range(-3f, 3f);

        Vector3 shotDir =
            Quaternion.Euler(0, spread, 0) * dir;

        SpawnBullet(
            smgBulletPrefab,
            muzzle,
            shotDir,
            dmg,
            smgSpeed);
    }

    PlayShootSound();
}
   void FireShotgun()
{
    Transform target = FindNearestZombie(20f);
    if (target == null) return;

    int muzzleIndex;
    Transform muzzle = GetNextValidMuzzle(out muzzleIndex);

    if (muzzle == null)
        return;

    PlayFireEffects(muzzleIndex, 1.5f);

    int pellets = 5;
    float dmg = shotgunDamage;

    if (shotgunLevel == 2)
    {
        pellets = 7;
        dmg *= 2f;
    }
    else if (shotgunLevel == 3)
    {
        pellets = 9;
        dmg *= 3f;
    }

    Vector3 dir = GetDir(muzzle, target.position);

    for (int i = 0; i < pellets; i++)
    {
        float angle =
            Mathf.Lerp(-40f, 40f,
            (float)i / (pellets - 1));

        Vector3 shotDir =
            Quaternion.Euler(0, angle, 0) * dir;

        SpawnBullet(
            shotgunBulletPrefab,
            muzzle,
            shotDir,
            dmg,
            shotgunSpeed);
    }

    PlayShootSound();
}
   void FireFlamethrower()
{
    Transform target = FindNearestZombie(flameRange);
    if (target == null) return;

    float dmg = flameDamage;
    float scale = 1f;

    if (flameLevel == 2)
    {
        dmg *= 2f;
        scale = 2f;
    }
    else if (flameLevel == 3)
    {
        dmg *= 3f;
        scale = 4f;
    }

    int muzzleIndex;
    Transform muzzle = GetNextValidMuzzle(out muzzleIndex);

    if (muzzle == null)
        return;

    PlayFireEffects(muzzleIndex, scale);

    Vector3 dir = GetDir(muzzle, target.position);

    SpawnBullet(
        flamethrowerBulletPrefab,
        muzzle,
        dir,
        dmg,
        flameSpeed);

    PlayShootSound();
}
    void SpawnBullet(
    GameObject prefab,
    Transform muzzle,
    Vector3 direction,
    float damage,
    float speed)
{
    if (prefab == null || muzzle == null)
        return;

    direction.y = 0;
    direction.Normalize();

    GameObject obj =
        Instantiate(
            prefab,
            muzzle.position,
            Quaternion.LookRotation(direction));

    Bullet b =
        obj.GetComponent<Bullet>();

    if (b != null)
    {
        bool isFlame =
            currentWeapon ==
            WeaponType.Flamethrower;

        b.Setup(
            damage,
            speed,
            !isFlame);

        b.useMaxDistance =
            isFlame;

        b.maxDistance =
            flameRange;
    }
}

    Transform FindNearestZombie(float range)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Zombie");

        Transform nearest = null;
        float closest = range;

        foreach (GameObject e in enemies)
        {
            if (!e.activeInHierarchy) continue;

            float dist = Vector3.Distance(transform.position, e.transform.position);

            if (dist < closest)
            {
                closest = dist;
                nearest = e.transform;
            }
        }

        if (playerController != null)
            playerController.SetShooting(nearest != null);

        return nearest;
    }

    void UpdateWeaponVisual()
{
    if (smgObject != null)
        smgObject.SetActive(currentWeapon == WeaponType.SMG);

    if (shotgunObject != null)
        shotgunObject.SetActive(currentWeapon == WeaponType.Shotgun);

    if (flamethrowerObject != null)
        flamethrowerObject.SetActive(currentWeapon == WeaponType.Flamethrower);

    foreach (GameObject fire in fireObjects)
    {
        if (fire != null)
            fire.SetActive(false);
    }
}
    public void SwitchWeapon()
    {
        currentWeapon++;

        if ((int)currentWeapon > (int)WeaponType.Flamethrower)
            currentWeapon = WeaponType.SMG;

        UpdateWeaponVisual();
    }
}