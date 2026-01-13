using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System; 
[CreateAssetMenu(fileName = "New Character Data", menuName = "CharacterStats/Character Data")]
public class CharacterData_SO : ScriptableObject
{
    [Header("Base")]
    public float maxHealth;
    public float currentHealth;
    public float baseDefence;
    public float currentDefence;
    [Header("Kill")]
    public int killPoint;
    [Header("Level")]
    public int currentLevel;
    public int maxLevel;
    public int baseExp;
    public int currentExp;
    public float levelBuff;
    [Header("Attack")]
    public float attackRange;
    public float skillRange;
    public float coolDown;
    public int minDamage;
    public int maxDamage;
    public float criticalMultiplier;
    public float criticalChance;

    public float LevelMultiplier
    {
        get { return 1 + (currentLevel - 1) * levelBuff; }
    }
    public void UpdateExp(int point)
    {
        currentExp += point;
        if(currentExp>=baseExp)
        {
            LevelUp();
        }
    }   
    private void LevelUp()
    {
        currentLevel=Math.Clamp(currentLevel+1,0,maxLevel);
        baseExp += (int)(baseExp * LevelMultiplier);
        maxHealth = (int)(maxHealth * LevelMultiplier);
        currentHealth = maxHealth;       
    }

}
