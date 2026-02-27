using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public int level;
    public int currentExp;
    public int expToNextLevel;
    public int coin;
    public int pixel;

    public float attackPower;
    public float attackSpeed;
    public float critChance;
    public float critDamage;

    public float coinBonus;
    public float pixelBonus;

    public int[] upgradeCoin = new int[6];
    public int[] upgradeLevel = new int[6];
}
