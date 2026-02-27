using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSlimeData", menuName = "Monster/SlimeData")]
public class SlimeData : ScriptableObject
{
    [Header("기본 정보")]
    public string slimeName;
    public Sprite slimeSprite;
    
    [Header("능력치")]
    public float maxHealth;

    [Header("보상")]
    public int coinReward;
    public int pixelReward;
    public int expReward;
    
    [Header("출현 확률 (%)")]
    [Range(0f, 100f)] public float spawnPercent;

    [Header("등장 조건")]
    public int minLevel = 1;
    public int maxLevel = 99;

    [Header("애니메이션")]
    public AnimationClip idleAnimation;
    public int number;

    [Header("특수 능력")]
    [Tooltip("체력을 2배로 증가시킬 확률(%)")] [Range(0f, 100f)]
    public float doubleHealthChance = 0f;

    [Tooltip("코인을 2배 드랍할 확률(%)")]
    public bool canDoubleCoin = false;
    [Range(0f, 100f)] public float doubleCoinChance = 0f;

    [Tooltip("모든 보상을 3배로 드랍할 수 있는가?")] 
    public bool canTripleAllRewards = false;
    [Range(0f, 100f)] public float tripleAllChance = 0f;

    [Tooltip("코인을 3배로 드랍할 확률(%)")]
    [Range(0f, 100f)] public float tripleCoinChance = 0f;
    
    [Tooltip("픽셀을 3배로 드랍할 확률(%)")]
    [Range(0f, 100f)] public float triplePixelChance = 0f;
}
