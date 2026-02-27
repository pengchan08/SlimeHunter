using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerStats : MonoBehaviour
{
    [Header("레벨 및 경험치")]
    public int level = 1;
    public int currentExp = 0;
    public int expToNextLevel = 10;
    public int maxLevel = 50;
    
    [Header("보유 자원")]
    public int coin = 0;
    public int pixel = 0;

    private float coinRemainder = 0f;
    private float pixelRemainder = 0f;

    [Header("전투 스탯")]
    [Tooltip("플레이어의 공격력")]
    public float attackPower = 1f;
    
    [Tooltip("공격 속도 (초당 공격 횟수)")]
    public float attackSpeed = 1.0f;

    [Tooltip("크리티컬 확률 (%)")]
    [Range(0f, 100f)] public float critChance = 3f;

    [Tooltip("크리티컬 데미지 배율 (1.5 = 150%)")]
    public float critDamage = 1.5f;
    public bool LastAttackWasCrit { get; private set; }

    [Header("보상 증가율 (%)")]
    [Tooltip("코인 획득량 증가율 (%)")]
    public float coinBonus = 0f;

    [Tooltip("픽셀 획득량 증가율 (%)")]
    public float pixelBonus = 0f;
    
    [Header("배경 변경")]
    public SpriteRenderer backgroundRenderer; // 배경 이미지
    public Animator backgroundAnimator;       // 배경 애니메이션

    public Sprite normalBackground;           // 1~9레벨
    public Sprite midBackground;              // 10~19레벨
    public Sprite highBackground;             // 20레벨 이상

    private UIManager ui;

    void Start()
    {
        ui = FindObjectOfType<UIManager>();
        ui.UpdateBossUnlockUI();
        
        string savedBG = PlayerPrefs.GetString("CurrentBG", "1");
        backgroundAnimator.SetTrigger($"{savedBG}");
    }
    
    void Update()
    {
        UpdateUI();
        UpdateBackgroundByLevel();
    }
    
    public void UpdateBackgroundByLevel()
    {
        if (level < 10)
        {
            backgroundRenderer.sprite = normalBackground;
            backgroundAnimator.SetTrigger("Lv1");   // 예: 기본 애니메이션
            ChangeBackground("1");
        }
        else if (level < 20)
        {
            backgroundRenderer.sprite = midBackground;
            backgroundAnimator.SetTrigger("Lv10");  // 10레벨 배경 애니
            ChangeBackground("10");
        }
        else
        {
            backgroundRenderer.sprite = highBackground;
            backgroundAnimator.SetTrigger("Lv20");  // 20레벨 배경 애니
            ChangeBackground("20");
        }
    }

    public void AddExp(int amount)
    {
        if (level >= maxLevel)
        {
            currentExp = expToNextLevel;
            UpdateUI();
            return;
        }
        
        currentExp += amount;
        
        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            LevelUp();

            if (level >= maxLevel)
            {
                currentExp = expToNextLevel;
                break;
            }
        }

        UpdateUI();
    }

    void LevelUp()
    {
        if (level > maxLevel)
        {
            level = maxLevel;
            return;
        }
        
        ui.UpdateBossUnlockUI();
        ui.ShowLevelUpMessage();
        
        level++;
        SoundManager.instance.PlayLevelUp();
        
        if (level <= 11) 
            expToNextLevel += 10;
        else if (level < 48) 
            expToNextLevel += 150;
        else
            expToNextLevel += 200;
        
        Debug.Log($"레벨 업! 현재 레벨: {level}");

        CheckBossUnlock();
        UpdateBackgroundByLevel();

        if (level % 3 == 0 && level < 31) 
            ApplyStatBonus();
    }
    
    void ChangeBackground(string index)
    {
        string current = PlayerPrefs.GetString("CurrentBG", "1");
        if (current == index)
            return;
        
        // 저장
        PlayerPrefs.SetString("CurrentBG", index);
        PlayerPrefs.Save();
    }
    
    void CheckBossUnlock()
    {
        if (level >= 10 && PlayerPrefs.GetInt("Boss1Unlocked", 0) == 0)
        {
            PlayerPrefs.SetInt("Boss1Unlocked", 1);
        }
        
        if (level >= 20 && PlayerPrefs.GetInt("Boss2Unlocked", 0) == 0)
        {
            PlayerPrefs.SetInt("Boss2Unlocked", 1);
        }
        
        if (level >= 30 && PlayerPrefs.GetInt("Boss3Unlocked", 0) == 0)
        {
            PlayerPrefs.SetInt("Boss3Unlocked", 1);
        }
        
        PlayerPrefs.Save();
    }

    void ApplyStatBonus()
    {
        attackPower += 1.0f;
        attackSpeed = Mathf.Max(0.4f, attackSpeed - 0.04f);
        critChance += 1f;
        critDamage += 0.1f;
        coinBonus += 50f;
        pixelBonus += 50f;
        ui.UpdateUI();
    }

    public void AddCoin(float baseAmount)
    {
        float finalAmount = baseAmount * (1f + coinBonus / 100f);
        coinRemainder += finalAmount;

        int gainedCoins = Mathf.FloorToInt(coinRemainder);
        coinRemainder -= gainedCoins;

        if (coin >= 999999)
            coin = 999999;
        else
            coin += gainedCoins;
        
        UpdateUI();
    }

    public void AddPixel(float baseAmount)
    {
        float finalAmount = baseAmount * (1f + pixelBonus / 100f);
        
        int gainedPixels = Mathf.FloorToInt(finalAmount);
        pixelRemainder += finalAmount - gainedPixels;
        
        if (pixelRemainder >= 1f)
        {
            int extra = Mathf.FloorToInt(pixelRemainder);
            gainedPixels += extra;
            pixelRemainder -= extra;
        }

        if (pixel >= 99999)
            pixel = 99999;
        else
            pixel += Mathf.RoundToInt(gainedPixels);
        
        UpdateUI();
    }

    public float CalculateDamage()
    {
        float damage = attackPower;
        bool isCrit = Random.Range(0f, 100f) < critChance;
        LastAttackWasCrit = isCrit;

        if (isCrit)
        {
            damage *= critDamage;
        }

        return damage;
    }

    public void UpdateUI()
    {
        if (ui != null)
        {
            ui.UpdateExp(currentExp, expToNextLevel, level);
            ui.UpdateCoin(coin);
            ui.UpdatePixel(pixel);
        }
    }
    
    public void SaveToData(GameData data)
    {
        data.level = level;
        data.currentExp = currentExp;
        data.expToNextLevel = expToNextLevel;
    
        data.coin = coin;
        data.pixel = pixel;
    
        data.attackPower = attackPower;
        data.attackSpeed = attackSpeed;
        data.critChance = critChance;
        data.critDamage = critDamage;
    
        data.coinBonus = coinBonus;
        data.pixelBonus = pixelBonus;
    }
    
    public void LoadFromData(GameData data)
    {
        level = data.level;
        currentExp = data.currentExp;
        expToNextLevel = data.expToNextLevel;
    
        coin = data.coin;
        pixel = data.pixel;
    
        attackPower = data.attackPower;
        attackSpeed = data.attackSpeed;
        critChance = data.critChance;
        critDamage = data.critDamage;
    
        coinBonus = data.coinBonus;
        pixelBonus = data.pixelBonus;
        
        UpdateUI();
    }
}