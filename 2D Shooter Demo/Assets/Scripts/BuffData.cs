using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BuffData
{

    public int healthIncreaseLevel;
    public int bulletDIncreaseLevel;
    public int meleeDIncreaseLevel;
    public int moneee;

    public List<string> activeRunBuffs;
    public BuffData(BuffSystem buffSystem) 
    {
        healthIncreaseLevel = buffSystem.healthlvl;
        bulletDIncreaseLevel = buffSystem.bulletlvl;
        meleeDIncreaseLevel= buffSystem.meleelvl;
        activeRunBuffs = buffSystem.activeBuffNames;
        moneee = buffSystem.money;
    }
}
