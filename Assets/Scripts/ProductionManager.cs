using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI; 

public class ProductionManager : MonoBehaviour
{
    public Text totalStoredText;
    private List<ProducerSlime> allProducers = new List<ProducerSlime>();
    public static ProductionManager Instance;
    
    void Awake()
    {
        Instance = this;
    }

    public void Register(ProducerSlime slime)
    {
        if (!allProducers.Contains(slime))
            allProducers.Add(slime);
    }
    
    void Update()
    {
        UpdateTotalStoredText();
    }

    public void UpdateTotalStoredText()
    {
        float totalCoins = 0f;
        float totalPixels = 0f;
        float totalExp = 0f;

        foreach (var slime in allProducers)
        {
            switch (slime.data.productionType)
            {
                case ProducerSlimeData.ProductionType.Coin:
                    totalCoins += slime.data.storedAmount;
                    break;
                case ProducerSlimeData.ProductionType.Pixel:
                    totalPixels += slime.data.storedAmount;
                    break;
                case ProducerSlimeData.ProductionType.Exp:
                    totalExp += slime.data.storedAmount;
                    break;
            }
        }

        totalStoredText.text =
            "저장된 생산량\n" +
            $"<color=#C8C82C>코인</color>: {totalCoins:F0}\n" +
            $"<color=#AB39FF>픽셀</color>: {totalPixels:F0}\n" +
            $"<color=#0EC623>경험치</color>: {totalExp:F0}";
    }
    
    public float GetStoredAmount(ProducerSlimeData.ProductionType type)
    {
        float total = 0f;

        foreach (var slime in allProducers)
        {
            if (slime.data.productionType == type)
                total += slime.data.storedAmount;
        }

        return total;
    }
}
