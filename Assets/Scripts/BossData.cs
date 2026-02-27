using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BossData
{
    public string bossName;
    public Sprite bossSprite;
    public float maxHealth;
    public float currentHealth;

    public float timeLimit; // 제한 시간
    public int coinReward; // 코인 보상
    public int pixelReward; // 픽셀 보상
    public int expReward; // 경험치 보상

    public int unlockLevel; // 해금 레벨
    
    public bool hasShield = false;
    public int shieldCount = 5;
    public float shieldInterval = 10f;

    public bool canHeal = false;
    public bool canDebuffCrit = false;
    
    public bool canDebuffAttack;   // 공격력 감소
    public int debuffAmount;       // 감소할 공격력 (15)
    public float healAmount;       // 회복량 (500)
    public float skillInterval;    // 스킬 주기 (15초)
    public float debuffDuration;   // 디버프 유지시간 (5초)

}
