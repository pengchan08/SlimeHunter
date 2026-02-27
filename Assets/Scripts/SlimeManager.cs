using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class SlimeManager : MonoBehaviour
{
    [Header("데이터 관리")]
    public List<SlimeData> slimeList;
    public Slime targetSlime;
    private Slime slime;

    void Start()
    {
        slime = FindObjectOfType<Slime>();
        
        SpawnRandomSlime();
    }

    public void SpawnRandomSlime()
    {
        PlayerStats player = FindObjectOfType<PlayerStats>();
        
        SlimeData selected = GetRandomSlimeByPercent(player.level);

        if (selected == null)
        {
            Debug.LogWarning("슬라임 데이터를 찾을 수 없습니다!");
            return;
        }

        targetSlime.SetData(selected);
    }
    
    public void GiveReward(SlimeData data)
    {
        PlayerStats player = FindObjectOfType<PlayerStats>();

        int coin = data.coinReward;
        int pixel = data.pixelReward;
        int exp = data.expReward;

        if (data.canTripleAllRewards)
        {
            float roll = Random.Range(0f, 100f);
            if (roll < data.tripleAllChance)
            {
                coin *= 3;
                pixel *= 3;
                exp *= 3;
                slime.Setcondition("코인 픽셀 경험치", 3);
            }
        }

        if (data.canDoubleCoin)
        {
            float roll = Random.Range(0f, 100f);
            if (roll < data.doubleCoinChance)
            {
                coin *= 2;
                slime.Setcondition("코인", 2);
            }
        }

        float coinRoll = Random.Range(0f, 100f);
        if (coinRoll < data.tripleCoinChance)
        {
            coin *= 3;
            slime.Setcondition("코인", 3);
        }

        float pixelRoll = Random.Range(0f, 100f);
        if (pixelRoll < data.triplePixelChance)
        {
            pixel *= 3;
            slime.Setcondition("픽셀", 3);
        }
        
        player.AddExp(exp);
        player.AddCoin(coin);
        player.AddPixel(pixel);
    }
    
    SlimeData GetRandomSlimeByPercent(int playerLevel)
    {
        List<SlimeData> availableSlimes = new List<SlimeData>();
        foreach (var s in slimeList)
        {
            if (playerLevel >= s.minLevel && playerLevel <= s.maxLevel)
                availableSlimes.Add(s);
        }
        
        if (availableSlimes.Count == 0)
            return null;
        
        float total = 0f;
        foreach (var s in availableSlimes)
            total += s.spawnPercent;

        float rand = Random.Range(0f, total);
        float cumulative = 0f;

        foreach (var s in availableSlimes)
        {
            cumulative += s.spawnPercent;
            if (rand <= cumulative)
                return s;
        }

        return null;
    }
}