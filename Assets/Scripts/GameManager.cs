using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private PlayerStats playerStats;
    private UIManager uiManager;
    public int[] coin = new int[6] {10, 10, 30, 30, 40, 40};
    public int[] level = new int[6] {0, 0, 0, 0, 0, 0};
    public Text[] statText = new Text[6];
    public Text[] coinText = new Text[6];

    void Start()
    {
        playerStats = GameObject.Find("PlayerStats").GetComponent<PlayerStats>();
        uiManager = GameObject.Find("UIManager").GetComponent<UIManager>();
    }
    
    private void MaxUpgradeStat(int type)
    {
        coinText[type].text = "Max";
    }

    public void UpgradeStat(int type)
    {
        switch (type)
        {
            case 0:
                if (playerStats.coin >= coin[0] && level[0] < 30)
                {
                    playerStats.coin -= coin[0];
                    level[0]++;
                    coin[0] = Mathf.RoundToInt(10 * (level[0] * 1.2f));
                    playerStats.attackPower += 0.5f;
                    playerStats.UpdateUI();
                    uiManager.UpdateUI();
                    UpdateUI(0);
                    
                    if (level[0] >= 30) MaxUpgradeStat(0);
                }
                break;
            case 1:
                if (playerStats.coin >= coin[1] && level[1] < 30)
                {
                    playerStats.coin -= coin[1];
                    level[1]++;
                    coin[1] = Mathf.RoundToInt(10 * (level[1] * 1.2f));
                    playerStats.attackSpeed -= 0.02f;
                    playerStats.attackSpeed = Mathf.Max(0.1f, Mathf.Round(playerStats.attackSpeed * 100f) / 100f);
                    playerStats.UpdateUI();
                    uiManager.UpdateUI();
                    UpdateUI(1);
                    
                    if (level[1] >= 30) MaxUpgradeStat(1);
                }
                break;
            case 2:
                if (playerStats.coin >= coin[2] && level[2] < 30)
                {
                    playerStats.coin -= coin[2];
                    level[2]++;
                    coin[2] = Mathf.RoundToInt(30 * (level[2] * 1.2f));
                    playerStats.critChance += 0.5f;
                    playerStats.UpdateUI();
                    uiManager.UpdateUI();
                    UpdateUI(2);
                    
                    if (level[2] >= 30) MaxUpgradeStat(2);
                }
                break;
            case 3:
                if (playerStats.coin >= coin[3] && level[3] < 30)
                {
                    playerStats.coin -= coin[3];
                    level[3]++;
                    coin[3] = Mathf.RoundToInt(30 * (level[3] * 1.2f));
                    playerStats.critDamage += 0.05f;
                    playerStats.critDamage = Mathf.Round(playerStats.critDamage * 100f) / 100f;
                    playerStats.UpdateUI();
                    uiManager.UpdateUI();
                    UpdateUI(3);
                    
                    if (level[3] >= 30) MaxUpgradeStat(3);
                }
                break;
            case 4:
                if (playerStats.coin >= coin[4] && level[4] < 5)
                {
                    playerStats.coin -= coin[4];
                    level[4]++;
                    coin[4] = Mathf.RoundToInt(40 * (level[4] * 2f));
                    playerStats.coinBonus += 100f;
                    playerStats.UpdateUI();
                    uiManager.UpdateUI();
                    UpdateUI(4);
                    
                    if (level[4] >= 5) MaxUpgradeStat(4);
                }
                break;
            case 5:
                if (playerStats.coin >= coin[5] && level[5] < 5)
                {
                    playerStats.coin -= coin[5];
                    level[5]++;
                    coin[5] = Mathf.RoundToInt(40 * (level[5] * 2f));
                    playerStats.pixelBonus += 100f;
                    playerStats.UpdateUI();
                    uiManager.UpdateUI();
                    UpdateUI(5);
                    
                    if (level[5] >= 5) MaxUpgradeStat(5);
                }
                break;
        }
    }
    
    void UpdateUI(int type)
    {
        switch (type)
        {
            case 0:
                statText[0].text = $"Lv.{level[0]}\n공격력 +0.5";
                coinText[0].text = $"{coin[0]} 코인";
                break;
            case 1:
                statText[1].text = $"Lv.{level[1]}\n공격속도 -0.02초";
                coinText[1].text = $"{coin[1]} 코인";
                break;
            case 2:
                statText[2].text = $"Lv.{level[2]}\n크리티컬 확률 +0.5%";
                coinText[2].text = $"{coin[2]} 코인";
                break;
            case 3:
                statText[3].text = $"Lv.{level[3]}\n크리티컬 데미지 +5%";
                coinText[3].text = $"{coin[3]} 코인";
                break;
            case 4:
                statText[4].text = $"Lv.{level[4]}\n코인 획득량 +100%";
                coinText[4].text = $"{coin[4]} 코인";
                break;
            case 5:
                statText[5].text = $"Lv.{level[5]}\n픽셀 획득량 +100%";
                coinText[5].text = $"{coin[5]} 코인";
                break;
        }
    }
    
    public void UpdateUIAll()
    {
        for (int i = 0; i < 6; i++)
            UpdateUI(i);
    }
    
    public void SaveToData(GameData data)
    {
        for (int i = 0; i < 6; i++)
        {
            data.upgradeCoin[i] = coin[i];
            data.upgradeLevel[i] = level[i];
        }
    }

    public void LoadFromData(GameData data)
    {
        for (int i = 0; i < 6; i++)
        {
            coin[i] = data.upgradeCoin[i];
            level[i] = data.upgradeLevel[i];
        }

        UpdateUIAll();
    }

}
