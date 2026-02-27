using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewProducerSlime", menuName = "Monster/ProducerSlimeData")]
public class ProducerSlimeData : ScriptableObject
{
    [Header("기본 정보")]
    public string slimeName;
    public Sprite slimeSprite;

    [Header("생산 종류")]
    public ProductionType productionType;
    public enum ProductionType { Coin, Pixel, Exp }

    [Header("구매 관련")]
    public int baseCost; // 코인 구매 비용
    public bool isPurchased = false;

    [Header("업그레이드 관련")]
    public int level = 1;
    public int maxLevel = 30;
    public float baseProductionAmount = 10f; // 기본 생산량
    public float productionGrowthPercent;    // 레벨당 생산량 증가율
    public float upgradeCostMultiplier;      // 업그레이드 시 픽셀 비용 증가

    [Header("생산 저장")]
    public float storedAmount = 0f;
}