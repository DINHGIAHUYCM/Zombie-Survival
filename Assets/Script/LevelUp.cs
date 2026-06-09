using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LevelUp : MonoBehaviour
{
    [Header("Reference")]
    public GunSystem gunSystem;

    [Header("Upgrade Panel")]
    public GameObject upgradePanel;

    [Header("Buttons")]
    public Button smgButton;
    public Button shotgunButton;
    public Button flamethrowerButton;

    [Header("Weapon Level Text")]
    public TMP_Text smgLevelText;
    public TMP_Text shotgunLevelText;
    public TMP_Text flameLevelText;

    [Header("Weapon Buff Text")]
    public TMP_Text smgBuffText;
    public TMP_Text shotgunBuffText;
    public TMP_Text flameBuffText;

    [Header("EXP UI")]
    public TMP_Text expText;
    public TMP_Text levelText;

    [Header("Star Milestones")]
    public GameObject[] starTier1; // 150 EXP
    public GameObject[] starTier2; // 300 EXP
    public GameObject[] starTier3; // 500 EXP

    [Header("Reward")]
    public int playerPoints;

    private int nextExpThreshold = 50;
    private bool panelOpened = false;

    private bool tier1Unlocked;
    private bool tier2Unlocked;
    private bool tier3Unlocked;

    private const int MAX_LEVEL = 10;
    private const int EXP_PER_LEVEL = 50;
    private const int MAX_EXP = 500;

    private const int STAR_1_EXP = 150;
    private const int STAR_2_EXP = 300;
    private const int STAR_3_EXP = 500;

    public static int CurrentLevel = 1;

    [Header("Soldiers")]
public GameObject[] soldiers;

private int lastLevel = 1;

    void Start()
    {
        playerPoints = 0;

tier1Unlocked = false;
tier2Unlocked = false;
tier3Unlocked = false;

CurrentLevel = 1;

lastLevel = 1;

if (soldiers != null)
{
    for (int i = 0; i < soldiers.Length; i++)
    {
        if (soldiers[i] != null)
            soldiers[i].SetActive(false);
    }

    if (soldiers.Length > 0 &&
        soldiers[0] != null)
    {
        soldiers[0].SetActive(true);
    }
}

nextExpThreshold = 50;
        PlayerPrefs.SetInt("EXP", 0);
        PlayerPrefs.Save();

        Time.timeScale = 1f;

        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        if (smgButton != null)
            smgButton.onClick.AddListener(UpgradeSMG);

        if (shotgunButton != null)
            shotgunButton.onClick.AddListener(UpgradeShotgun);

        if (flamethrowerButton != null)
            flamethrowerButton.onClick.AddListener(UpgradeFlame);

        DisableAllStars();

        UpdateUI();
        UpdateExpUI();

        StartCoroutine(UpdateExpRoutine());
    }

void UpdateSoldiers(int level)
{
    if (soldiers == null)
        return;

    int activeCount =
        Mathf.Clamp(
            level,
            0,
            soldiers.Length
        );

    for (int i = 0; i < activeCount; i++)
    {
        if (soldiers[i] != null)
            soldiers[i].SetActive(true);
    }
}
    void Update()
    {
        if (gunSystem == null)
            return;

if (AllWeaponsMax())
{
    panelOpened = false;
    return;
}
        int exp = PlayerPrefs.GetInt("EXP", 0);

        if (exp >= nextExpThreshold && !panelOpened)
        {
            panelOpened = true;
            nextExpThreshold += 50;

            OpenUpgradePanel();
        }
    }

    IEnumerator UpdateExpRoutine()
    {
        while (true)
        {
            UpdateExpUI();

            yield return new WaitForSecondsRealtime(1f);
        }
    }

    void DisableAllStars()
    {
        foreach (GameObject obj in starTier1)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        foreach (GameObject obj in starTier2)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        foreach (GameObject obj in starTier3)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    void UpdateExpUI()
{
    int exp = PlayerPrefs.GetInt("EXP", 0);

    //----------------------------------
    // EXP TEXT
    //----------------------------------

    int displayExp = Mathf.Clamp(
        exp,
        0,
        MAX_EXP
    );

    if (expText != null)
    {
        expText.text =
            displayExp + "/" + MAX_EXP;
    }

    //----------------------------------
    // LEVEL
    //----------------------------------

    int level = Mathf.Clamp(
        (exp / EXP_PER_LEVEL) + 1,
        1,
        MAX_LEVEL
    );

    CurrentLevel = level;

if (level > lastLevel)
{
    UpdateSoldiers(level);
    lastLevel = level;
}

    if (levelText != null)
    {
        levelText.text =
            "LV " + level;
    }

    //----------------------------------
    // STAR TIER 1 (150 EXP)
    //----------------------------------

    if (!tier1Unlocked &&
        exp >= STAR_1_EXP)
    {
        tier1Unlocked = true;

        playerPoints++;

        if (starTier1 != null)
        {
            foreach (GameObject obj in starTier1)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        Debug.Log(
            "Unlocked Star Tier 1");
    }

    //----------------------------------
    // STAR TIER 2 (300 EXP)
    //----------------------------------

    if (!tier2Unlocked &&
        exp >= STAR_2_EXP)
    {
        tier2Unlocked = true;

        playerPoints++;

        if (starTier2 != null)
        {
            foreach (GameObject obj in starTier2)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        Debug.Log(
            "Unlocked Star Tier 2");
    }

    //----------------------------------
    // STAR TIER 3 (500 EXP)
    //----------------------------------

    if (!tier3Unlocked &&
        exp >= STAR_3_EXP)
    {
        tier3Unlocked = true;

        playerPoints++;

        if (starTier3 != null)
        {
            foreach (GameObject obj in starTier3)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        Debug.Log(
            "Unlocked Star Tier 3");
    }
}
    void OpenUpgradePanel()
    {
        if (AllWeaponsMax())
            return;

        UpdateUI();

        if (upgradePanel != null)
            upgradePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    void CloseUpgradePanel()
    {
        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        Time.timeScale = 1f;
        panelOpened = false;
    }

    void UpgradeSMG()
    {
        if (gunSystem == null)
            return;

        gunSystem.UpgradeSMG();

        UpdateUI();
        CloseUpgradePanel();
    }

    void UpgradeShotgun()
    {
        if (gunSystem == null)
            return;

        gunSystem.UpgradeShotgun();

        UpdateUI();
        CloseUpgradePanel();
    }

    void UpgradeFlame()
    {
        if (gunSystem == null)
            return;

        gunSystem.UpgradeFlamethrower();

        UpdateUI();
        CloseUpgradePanel();
    }

    void UpdateUI()
    {
        if (gunSystem == null)
            return;

        //----------------------------------
        // LEVEL STARS
        //----------------------------------

        if (smgLevelText != null)
            smgLevelText.text = GetStars(gunSystem.smgLevel);

        if (shotgunLevelText != null)
            shotgunLevelText.text = GetStars(gunSystem.shotgunLevel);

        if (flameLevelText != null)
            flameLevelText.text = GetStars(gunSystem.flameLevel);

        //----------------------------------
        // NEXT UPGRADE INFO
        //----------------------------------

        if (smgBuffText != null)
            smgBuffText.text = GetSMGBuff(gunSystem.smgLevel);

        if (shotgunBuffText != null)
            shotgunBuffText.text = GetShotgunBuff(gunSystem.shotgunLevel);

        if (flameBuffText != null)
            flameBuffText.text = GetFlameBuff(gunSystem.flameLevel);

        //----------------------------------
        // BUTTON STATE
        //----------------------------------

        if (smgButton != null)
            smgButton.gameObject.SetActive(gunSystem.smgLevel < 3);

        if (shotgunButton != null)
            shotgunButton.gameObject.SetActive(gunSystem.shotgunLevel < 3);

        if (flamethrowerButton != null)
            flamethrowerButton.gameObject.SetActive(gunSystem.flameLevel < 3);
    }

string GetStars(int level)
{
    return level.ToString();
}
    string GetSMGBuff(int level)
    {
        switch (level)
        {
            case 1:
                return "NEXT UPGRADE\n+3 Bullets\n+Spread Shot";

            case 2:
                return "NEXT UPGRADE\n+5 Bullets\n+5 Damage";

            case 3:
                return "MAX LEVEL";
        }

        return "";
    }

    string GetShotgunBuff(int level)
    {
        switch (level)
        {
            case 1:
                return "NEXT UPGRADE\n+7 Pellets\nx2 Damage";

            case 2:
                return "NEXT UPGRADE\n+9 Pellets\nx3 Damage";

            case 3:
                return "MAX LEVEL";
        }

        return "";
    }

    string GetFlameBuff(int level)
    {
        switch (level)
        {
            case 1:
                return "NEXT UPGRADE\nx2 Damage\nx2 Size";

            case 2:
                return "NEXT UPGRADE\nx3 Damage\nx4 Size";

            case 3:
                return "MAX LEVEL";
        }

        return "";
    }

    bool AllWeaponsMax()
    {
        return gunSystem.smgLevel >= 3 &&
               gunSystem.shotgunLevel >= 3 &&
               gunSystem.flameLevel >= 3;
    }
}