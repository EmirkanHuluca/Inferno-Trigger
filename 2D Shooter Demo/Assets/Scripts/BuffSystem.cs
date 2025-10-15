using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

public class BuffSystem : MonoBehaviour
{
    public List<int> healthIncrease=new List<int> { 10, 14, 19, 21, 24, 28, 31, 33, 37, 40 };
    public List<int> bulletDamageIncrease=new List<int> { 1, 3, 5, 7, 10, 12, 15, 16, 18, 20 };
    public List<int> melleDamageIncrase = new List<int> {5,8,11,13,15,17,18,20,23,25 };


    public static int healthIncreaseLevel = 0;
    public static int bulletDamageIncreaseLevel = 0;
    public static int meleeDamageIncreaseLevel = 0;
    public static int Money;

    public Transform healthLevelIndýcatorGroup;
    public Transform bulletLevelIndýcatorGroup;
    public Transform meleeLevelIndicatorGroup;

    public int healthlvl;
    public int bulletlvl;
    public int meleelvl;
    public int money;


    public static bool vampire; //done
    public static bool swordWave; //done
    public static bool shielded; //done
    public static bool explosion; //done
    public static bool skipDeath; //done
    public static bool hpUp; //done
    public static bool fireRateUp; //done

    public bool vampireB; //done
    public bool swordWaveB; //done
    public bool shieldedB; //done
    public bool explosionB; //done
    public bool skipDeathB; //done
    public bool hpUpB; //done
    public bool fireRateUpB; //done



    //public List<bool> buffBools = new List<bool> {vampire,swordWave,shielded,explosion,skipDeath,hpUp,fireRateUp };
    private List<string> buffNames = new List<string>{ "vampire", "swordWave", "shielded", "explosion", "skipDeath", "hpUp", "fireRateUp" };
    public List<string> avabileBuffNames;
    public List<string> activeBuffNames;
    public static int activeBuffCount;
    private static BuffSystem instance;


    public BuffData buffData;
    public string buffDataFileName="buffdata.json";
    public static BuffData bData;
    public GameData gameData;
    public static GameData gamedata;
    public string gameDataFileName = "gamedata.json";


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // If another instance exists, destroy this one
            Destroy(gameObject);
        }
    }
    void Start()
    {
        buffData = SaveSystem.ReadFromJSON<BuffData>(buffDataFileName);
        gameData= SaveSystem.ReadFromJSON<GameData>(gameDataFileName);
        gamedata = gameData;
        
        if (buffData != null)
        {
            healthIncreaseLevel = buffData.healthIncreaseLevel;
            bulletDamageIncreaseLevel = buffData.bulletDIncreaseLevel;
            meleeDamageIncreaseLevel = buffData.meleeDIncreaseLevel;
            money = buffData.moneee;
        }
        for(int x=0; x < buffNames.Count; x++)
        {
            avabileBuffNames.Add(buffNames[x]);
        }

        

        
    }

    // Update is called once per frame
    void Update()
    {
        healthlvl= healthIncreaseLevel;
        bulletlvl = bulletDamageIncreaseLevel;
        meleelvl = meleeDamageIncreaseLevel;
        Money = money;
    }

    public void RenewGameData()
    {
        gameData = SaveSystem.ReadFromJSON<GameData>(gameDataFileName);
        gamedata = gameData;
    }
    public void RenewBuffData()
    {
        buffData = SaveSystem.ReadFromJSON<BuffData>(buffDataFileName);
        bData = buffData;

        
    }
    
    public void UpdatUpgrades(Transform groupName,int lvl)
    {
        for(int x=0; x < lvl; x++)
        {
            groupName.GetChild(x).GetComponent<Image>().color= Color.green;
        }
    }
    public void UpgradeHealth()
    {
        bool res = CheckSpending(healthIncreaseLevel);
        if (healthIncreaseLevel < 10 && res == true)
        {
            healthIncreaseLevel++;
            healthlvl= healthIncreaseLevel;
            healthLevelIndýcatorGroup.GetChild(healthIncreaseLevel - 1).GetComponent<Image>().color = Color.green;
        }
        SavePermaBuffs();
    }
    public void UpgradeGDamage()
    {
        bool res = CheckSpending(bulletDamageIncreaseLevel);
        if (bulletDamageIncreaseLevel < 10 && res == true)
        {
            bulletDamageIncreaseLevel++;
            bulletLevelIndýcatorGroup.GetChild(bulletDamageIncreaseLevel - 1).GetComponent<Image>().color = Color.green;
        }
        SavePermaBuffs();
    }

    public void UpgradeSDamage()
    {
        bool res = CheckSpending(meleeDamageIncreaseLevel);
        if (meleeDamageIncreaseLevel < 10 && res == true)
        {
            meleeDamageIncreaseLevel++;
            meleeLevelIndicatorGroup.GetChild(meleeDamageIncreaseLevel - 1).GetComponent<Image>().color = Color.green;
        }
        SavePermaBuffs();

    }
    public int ReturnPrice(int lvl)
    {
        int price=0;
        switch (lvl)
        {
            case 0:
                price = 100;
                break;

            case 1:
                price = 150;
                break;
            case 2:
                price = 200;
                break;
            case 3:
                price = 250;
                break;
            case 4:
                price = 300;
                break;
            case 5:
                price = 350;
                break;
            case 6:
                price = 400;
                break;
            case 7:
                price = 450;
                break;
            case 8:
                price = 500;
                break;
            case 9:
                price = 550;
                break;

        }
        return price;
    }
    public bool CheckSpending(int lvl)
    {
        bool res=false;
        switch (lvl)
        {
            case 0:
                if (money > 100)
                {
                    res = true;
                    money -= 100;
                    Money = money;
                }
                break;

            case 1:
                if (money > 150)
                {
                    res = true;
                    money -= 150;
                    Money = money;
                }
                break;
            case 2:
                if (money > 200)
                {
                    res = true;
                    money -= 200;
                    Money = money;
                }
                break;
            case 3:
                if (money > 250)
                {
                    res = true;
                    money -= 250;
                    Money = money;
                }
                break;
            case 4:
                if (money > 300)
                {
                    res = true;
                    money -= 300;
                    Money = money;
                }
                break;
            case 5:
                if (money > 350)
                {
                    res = true;
                    money -= 350;
                    Money = money;
                }
                break;
            case 6:
                if (money > 400)
                {
                    res = true;
                    money -= 400;
                    Money = money;
                }
                break;
            case 7:
                if (money > 450)
                {
                    res = true;
                    money -= 450;
                    Money = money;
                }
                break;
            case 8:
                if (money > 500)
                {
                    res = true;
                    money -= 500;
                    Money = money;
                }
                break;
            case 9:
                if (money > 550)
                {
                    res = true;
                    money -= 550;
                    Money = money;
                }
                break;

        }

        

        return res;
    }
    public void GainMoney()
    {
        int gainedmoney;
        switch (GameManager.stageCounter)
        {
            case 0:
                gainedmoney = UnityEngine.Random.Range(5, 10);
                money += gainedmoney;
                Money= money;

                break;
            case 1:
                gainedmoney = UnityEngine.Random.Range(10, 15);
                money += gainedmoney;
                Money = money;
                break;
            case 2:
                gainedmoney = UnityEngine.Random.Range(15, 20);
                money += gainedmoney;
                Money = money;
                break;
            case 3:
                gainedmoney = UnityEngine.Random.Range(20, 25);
                money += gainedmoney;
                Money = money;
                break;
                
            case 4:
                gainedmoney = UnityEngine.Random.Range(25, 30);
                money += gainedmoney;
                Money = money;
                break;

        }
        SavePermaBuffs();
    }
    public void SavePermaBuffs()
    {
        buffData = new BuffData(this);
        bData = buffData;
        SaveSystem.SaveToJSON<BuffData>(buffData, buffDataFileName);
    }

    public void ResetBuffs()
    {
        avabileBuffNames.Clear();
        activeBuffNames.Clear();
        for (int x = 0; x < buffNames.Count; x++)
        {
            avabileBuffNames.Add(buffNames[x]);
        }
    }
    public void EmptyBuffData()
    {
        buffData.activeRunBuffs.Clear();
        activeBuffCount = 0;
        SaveSystem.SaveToJSON<BuffData>(buffData, buffDataFileName);

    }
    public void SetBuffs()
    {
        if(buffData== null)
        {

        }
        if (buffData != null)
        {
            if (buffData.activeRunBuffs != null)
            {
                foreach (string name in buffData.activeRunBuffs)
                {
                    InitializeSavedBuffs(name);
                }
            }
            
        }
        
    }
    public void InitializeSavedBuffs(string buffName)
    {
        if (activeBuffNames.Contains(buffName) == false)
        {
            activeBuffNames.Add(buffName);
            activeBuffCount = activeBuffNames.Count;
            avabileBuffNames.Remove(buffName);
        }
        
        switch (buffName)
        {
            case "vampire":
                vampire = true;
                break;

            case "swordWave":
                swordWave = true;
                break;

            case "shielded":
                shielded = true;
                break;

            case "explosion":
                explosion = true;
                break;

            case "skipDeath":
                skipDeath = true;
                break;

            case "hpUp":
                hpUp = true;
                break;

            case "fireRateUp":
                fireRateUp = true;
                break;

        }
    }
    public void InitializeBuff(string buffName,List<string> buffPool)
    {
        activeBuffNames.Add(buffName);
        activeBuffCount=activeBuffNames.Count;
        buffData= new BuffData(this);
        SaveSystem.SaveToJSON<BuffData>(buffData, buffDataFileName);
        bData = buffData;
        //avabileBuffNames.Remove(buffName);
        buffPool.Remove(buffName);
        for(int x = 0; x < buffPool.Count; x++)
        {
            avabileBuffNames.Add(buffPool[x]);
        }

        switch (buffName)
        {
            case "vampire":
                vampire = true;
                break;

            case "swordWave":
                swordWave = true;
                break;

            case "shielded":
                shielded = true;
                break;

            case "explosion":
                explosion = true;
                break;

            case "skipDeath":
                skipDeath = true;
                break;

            case "hpUp":
                hpUp = true;
                break;

            case "fireRateUp":
                fireRateUp = true;
                break;

        }

    }
    
    public List<string> CreateBuffPool()
    {
        List<string> pool = new List<string>();
        for(int x = 0; x < 3; x++)
        {
            int rand=Random.Range(0, avabileBuffNames.Count);
            pool.Add(avabileBuffNames[rand]);
            avabileBuffNames.Remove(avabileBuffNames[rand]);
        }
        

        return pool;

    }
}
