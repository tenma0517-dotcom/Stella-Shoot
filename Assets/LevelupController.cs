using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class LevelupController : MonoBehaviour
{
    public GameObject levelUpPanel;
    public Button[] upgradeButtons;
    public TMP_Text[] upgradeButtonTexts;
    public PlayerController player;
    int MaxBulletLevel = 4;
    int MaxMissileLevel = 4;
    int MaxLaserLevel = 4;
    int MaxPowerLevel = 4;
    int MaxSpeedLevel = 4;
    int MaxLevel = 10;
    enum UpgradeType
    {
        Missile,
        Laser,
        Bullet,
        Power,
        Speed
    }
    UpgradeType[] currentUpgrades = new UpgradeType[3];
    UpgradeType[] upgrades =
    {
        UpgradeType.Missile, UpgradeType.Laser, UpgradeType.Bullet, UpgradeType.Power, UpgradeType.Speed
    };
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelUpPanel.SetActive(false);
        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            int buttonIndex = i;
            upgradeButtons[i].onClick.AddListener(
                () => SelectUpgrade(buttonIndex)
            );
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ShowLevelUpPanel()
    {
        levelUpPanel.SetActive(true);
        List<UpgradeType> candidates = new List<UpgradeType>();
        foreach (UpgradeType upgrade in upgrades)
        {
            if (CanUpgrade(upgrade))
            {
                candidates.Add(upgrade);
            }
        }
        if (candidates.Count < 3)
        {
            Debug.LogWarning("Not enough upgrade candidates available.");
            for (int i = 0; i < upgradeButtons.Length; i++)
            {
                if (i < candidates.Count)
                {
                    upgradeButtons[i].gameObject.SetActive(true);
                }
                else
                {
                    upgradeButtons[i].gameObject.SetActive(false);
                }
            }
        }
        else 
        {
            for (int i = 0; i < upgradeButtons.Length; i++)
            {
                upgradeButtons[i].gameObject.SetActive(true);
            }
        }
        int displayCount = Mathf.Min(3, candidates.Count);
        for (int i = 0; i<3; i++)
        {
            int randomIndex = Random.Range(0, candidates.Count);
            currentUpgrades[i] = candidates[randomIndex];
            upgradeButtonTexts[i].text = GetUpgradeName(currentUpgrades[i]);
            candidates.RemoveAt(randomIndex);
        }
        Time.timeScale = 0f; // Pause the game
    }
    void SelectUpgrade(int buttonIndex) 
    {
        if (buttonIndex < 0 || buttonIndex >= currentUpgrades.Length)
            return;

        UpgradeType selectedUpgrade = currentUpgrades[buttonIndex];

        // 最大レベルなら何もしない
        if (!CanUpgrade(selectedUpgrade))
        {
            Debug.Log("この強化は最大レベルです。");
            return;
        }
        switch (selectedUpgrade)
        {
            case UpgradeType.Missile:
                UpgradeMissile();
                break;
            case UpgradeType.Laser:
                UpgradeLaser();
                break;
            case UpgradeType.Bullet:
                UpgradeBullet();
                break;
            case UpgradeType.Power:
                UpgradePower();
                break;
            case UpgradeType.Speed:
                UpgradeSpeed();
                break;
        }
        levelUpPanel.SetActive(false);
        Time.timeScale = 1f; // Resume the game
    }
    string GetUpgradeName(UpgradeType type) 
    {
        switch (type)
        {
            case UpgradeType.Missile:
                return "ミサイル";
            case UpgradeType.Laser:
                return "レーザー";
            case UpgradeType.Bullet:
                return "弾丸";
            case UpgradeType.Power:
                return "パワー";
            case UpgradeType.Speed:
                return "スピード";
            default:
                return "Unknown Upgrade";
        }
    }
    void UpgradeMissile()
    {
        // Implement missile upgrade logic here
        Debug.Log("Missile upgraded!");
        player.MissileLevel++;
    } 
    void UpgradeLaser() 
    {
        Debug.Log("Laser upgraded!");
        player.LaserLevel++;
    } 
    void UpgradeBullet() 
    {
        Debug.Log("Bullet upgraded!");
        player.BulletLevel++;
    }
    void UpgradePower()
    {
        Debug.Log("Power upgraded!");
        player.power += 0.5f; // Increase power by 0.5
        player.PowerLevel++;
    }
    void UpgradeSpeed()
    {
        Debug.Log("Speed upgraded!");
        player.Speed += 1.0f; // Increase speed by 1.0
        player.SpeedLevel++;
    }
    bool CanUpgrade(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.Missile:
                return player.MissileLevel < MaxMissileLevel;
            case UpgradeType.Laser:
                return player.LaserLevel < MaxLaserLevel;
            case UpgradeType.Bullet:
                return player.BulletLevel < MaxBulletLevel;
            case UpgradeType.Power:
                return player.PowerLevel < MaxPowerLevel;
            case UpgradeType.Speed:
                return player.SpeedLevel < MaxSpeedLevel;
            default:
                return false;
        }
    }
}
