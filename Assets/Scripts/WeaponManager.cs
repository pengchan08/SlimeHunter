using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponManager : MonoBehaviour
{
    private int level = 0;
    public Text weaponName;
    public SpriteRenderer weaponImage;
    public Sprite[] levelWeaponImage;
    public Text sellPixelText;
    public Text statText;
    public Text upgradeText;
    public Button upgradeButton;
    
    private float perLevelAttack = 0.15f;
    private float perLevelCrit = 1.0f;
    private int sellPixel = 10;

    private PlayerStats playerStats;
    private UIManager uiManager;

    void Start()
    {
        playerStats = GameObject.Find("PlayerStats").GetComponent<PlayerStats>();
        uiManager = GameObject.Find("UIManager").GetComponent<UIManager>();
        
        LoadWeaponData();
        
        weaponName.text = $"Lv.{level} 용사의 검";
        statText.text = $"공격력 +0\n크리티컬 확률 +0%";
    }
    
    void UpdateUI()
    {
        sellPixelText.text = $"강화 비용 : {sellPixel}픽셀";
        
        float totalAtkBonus = level * perLevelAttack;
        float totalCritBonus = level * perLevelCrit;
        
        statText.text = $"공격력 +{totalAtkBonus.ToString("F2")}\n크리티컬 확률 +{totalCritBonus.ToString("F1")}%";
        
        if (level >= 30)
        {
            sellPixelText.text = " ";
            upgradeText.text = "최대치";
            upgradeButton.interactable = false;
            if (levelWeaponImage != null && levelWeaponImage.Length > 6)
                weaponImage.sprite = levelWeaponImage[6];
        }
        else
        {
            upgradeText.text = "강화";
            upgradeButton.interactable = true;
            if (level < 5) weaponImage.sprite = levelWeaponImage[0];
            else if (level < 10) weaponImage.sprite = levelWeaponImage[1];
            else if (level < 15) weaponImage.sprite = levelWeaponImage[2];
            else if (level < 20) weaponImage.sprite = levelWeaponImage[3];
            else if (level < 25) weaponImage.sprite = levelWeaponImage[4];
            else if (level < 30) weaponImage.sprite = levelWeaponImage[5];
            else weaponImage.sprite = levelWeaponImage[6];
        }
    }

    public void Upgrade()
    {
        if (level >= 30)
            return;

        if (playerStats.pixel >= sellPixel)
        {
            playerStats.pixel -= sellPixel;
            
            playerStats.attackPower += perLevelAttack;
            playerStats.critChance += perLevelCrit;
            
            level += 1;
            sellPixel += 15;
            
            if (level < 5) weaponName.text = $"Lv.{level} 용사의 검";
            else if (level < 10) weaponName.text = $"Lv.{level} 빛나는 검";
            else if (level < 15) weaponName.text = $"Lv.{level} 강철의 검";
            else if (level < 20) weaponName.text = $"Lv.{level} 서리의 검";
            else if (level < 25) weaponName.text = $"Lv.{level} 마력의 검";
            else if (level < 30) weaponName.text = $"Lv.{level} 용군의 검";
            else weaponName.text = $"Lv.{level} 전설의 검";
            
            uiManager.UpdateUI();
            playerStats.UpdateUI();
            UpdateUI();
        }
        else
        {
            Debug.Log("픽셀 부족");
        }
    }
    
    public void SaveWeaponData()
    {
        PlayerPrefs.SetInt("WeaponLevel", level);
        PlayerPrefs.SetInt("WeaponSellPixel", sellPixel);
    
        PlayerPrefs.Save();
    }

    void LoadWeaponData()
    {
        level = PlayerPrefs.GetInt("WeaponLevel", 0);
        sellPixel = PlayerPrefs.GetInt("WeaponSellPixel", 10);

        // 무기 이름 다시 적용
        if (level < 5) weaponName.text = $"Lv.{level} 용사의 검";
        else if (level < 10) weaponName.text = $"Lv.{level} 빛나는 검";
        else if (level < 15) weaponName.text = $"Lv.{level} 강철의 검";
        else if (level < 20) weaponName.text = $"Lv.{level} 서리의 검";
        else if (level < 25) weaponName.text = $"Lv.{level} 마력의 검";
        else if (level < 30) weaponName.text = $"Lv.{level} 용군의 검";
        else weaponName.text = $"Lv.{level} 전설의 검";
    }
}   