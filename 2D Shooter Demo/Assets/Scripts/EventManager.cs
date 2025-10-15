using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventManager;

public class EventManager : MonoBehaviour
{
    public string CharId;
    public string lookDir;
    public BuffSystem BuffSystemObject;

    public static string lookDirr;
    

    public delegate void OnCollision(int damage,string id);
    public static event OnCollision onCol;

    public delegate void OnBuffSelect(List<string> buffPool);
    public static event OnBuffSelect onBuffSelect;

    public delegate void OnBuffSelected();
    public static event OnBuffSelected onBuffSelected;

    public delegate void OnShotFired();
    public static event OnShotFired onShotFired;

    public delegate void SetCamDir(string lookDir);
    public static event SetCamDir onCamDir;

    public delegate void OnDashEnd(BoxCollider2D pCollid);
    public static event OnDashEnd onDashEnd;

    public delegate void OnPlayerDeath();
    public static event OnPlayerDeath onPlayerDeath;
    public static event OnPlayerDeath onPlayerRevive;

    public delegate void OnGameQuit();
    public static event OnGameQuit onGameQuit;


    public delegate void OnGameLevelStart(List<int> hil, int lvl);
    public static event OnGameLevelStart startForHealth;
    public static event OnGameLevelStart startForGDamage;
    public static event OnGameLevelStart startForSDamage;

    
    private void Start()
    {
        BuffSystemObject = GameObject.Find("BuffSystemObject").GetComponent<BuffSystem>();
        startForHealth(BuffSystemObject.healthIncrease, BuffSystem.healthIncreaseLevel);
        startForGDamage(BuffSystemObject.bulletDamageIncrease,BuffSystem.bulletDamageIncreaseLevel);
        startForSDamage(BuffSystemObject.melleDamageIncrase, BuffSystem.meleeDamageIncreaseLevel);
        BuffSystemObject.SetBuffs();
    }
    private void Update()
    {
        
        
    }

    public void SelectingBuff()
    {
        List<string> buffPool=BuffSystemObject.CreateBuffPool();
        onBuffSelect(buffPool);
    }
    public void BuffSelected(string buffName,List<string> buffPool)
    {
        BuffSystemObject.InitializeBuff(buffName,buffPool);
        
        onBuffSelected();
    }

    
    public void OnQuit()
    {
        MenuScript.GameIsPaused = false;
        BuffSystemObject.ResetBuffs();
        
        
        onGameQuit();
        BuffSystemObject.RenewGameData();
    }
    public void PlayerDied()
    {
        if(BuffSystem.skipDeath==true)
        {
            onPlayerRevive();
            BuffSystem.skipDeath = false;
            
        }
        else
        {
            BuffSystemObject.ResetBuffs();
            BuffSystemObject.EmptyBuffData();
            onPlayerDeath();
            
        }
    }
    public void ZombieDied()
    {
        BuffSystemObject.GainMoney();
    }

    public void GameEnd()
    {
        BuffSystemObject.RenewBuffData();
    }
    public void SetDir(string dir)
    {
        this.lookDir = dir;
        lookDirr = dir;
        if(onCamDir!= null)
        {
            onCamDir(lookDir);
        }
    }
    public void LevelStarted(List<int> hil, int lvl)
    {
        startForHealth(hil, lvl);
    }
    public void ShotFired()
    {
        onShotFired();
    }

    public void SetId(string id,int damage)
    {
        this.CharId = id;
        if (onCol != null)
        {
            onCol(damage,id);
        }
    }
    
    public void ResetColliders(BoxCollider2D pCollider)
    {
        onDashEnd(pCollider);
    }

}
