using System;
using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private EventManager eventManager;

    [SerializeField]
    private List<Transform> SpawnLoc;
    [SerializeField]
    private GameObject ZombiePrefab;
    [SerializeField]
    private GameObject BossZombiePrefab;
    

    public List<GameObject> spawnedZombieList;

    public int stageNum;
    public int LevelCounter;
    public int PointCounter;
    public static int EnemyCounter;
    public static int spawnedCounter;
    public static int lvlCounter;
    public static int stageCounter;
    public int CoinCounter;
    public int HighScore;

   

    private bool funcCheck1;
    public bool funcCheck2;
    public bool funcCheck3;
    public bool buffTaken;
    private State state;

    public int enemyc;
    public int spawnc;
    private enum State
    {
        Wait,
        StartOfTheLevel,
        EndOfTheLevel,
        InLevel,
        BuffPicking,
    }

    public bool OnARun;

    

    public GameData gameData;
    public string gameDataFileName = "gamedata.json";
    public static GameData gData;

    public BuffData buffData;
    public string buffDataFileName = "buffdata.json";
    public static BuffData bData;
    //public SavebleInfo savebleInfo;

    public GameObject Teleporter;

    private void OnEnable()
    {
        EventManager.onBuffSelected += ContinueGame;
        EventManager.onPlayerDeath += PlayerDied;
        EventManager.onPlayerDeath += SaveGame;
        EventManager.onGameQuit += SaveGame;
    }
    private void OnDisable()
    {
        EventManager.onBuffSelected -= ContinueGame;
        EventManager.onPlayerDeath -= PlayerDied;
        EventManager.onPlayerDeath -= SaveGame;
        EventManager.onGameQuit -= SaveGame;
    }
    void Start()
    {
        gameData = SaveSystem.ReadFromJSON<GameData>(gameDataFileName);
        gData= gameData;
        //buffData=SaveSystem.ReadFromJSON<BuffData>(buffDataFileName);
        //bData = buffData;
        eventManager = GameObject.Find("GameManager").GetComponent<EventManager>();
        OnARun = true;
        Time.timeScale = 1f;
        EnemyCounter= 0;
        spawnedCounter= 0;
        //savebleInfo = new SavebleInfo(PointCounter, PointCounter, CoinCounter);
        //savebleInfo = FileHandler.ReadFromJson<SavebleInfo>("SaveableInfo.json");

        if (gameData==null)
        {
            
            LevelCounter = 1;
        }
        if (gameData != null&&gameData.onArun==false)
        {
            LevelCounter = 1;
        }
        if(gameData!= null&&gameData.onArun==true)
        {
            if(gameData.stageLvl==stageNum)
            {
                LevelCounter = gameData.inStageLvl;
            }
            else
            {
                LevelCounter = 1;
            }
        }
        Debug.Log(LevelCounter);
        state = State.Wait;
        stageCounter = stageNum;
        lvlCounter = LevelCounter;

    }


    void Update()
    {
        enemyc = EnemyCounter;
        spawnc= spawnedCounter;
        
        //Debug.Log(state);
        if (Input.GetKeyDown(KeyCode.H))
        {
            lvlCounter++;
            
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            
        }
        //Debug.Log(state);
        
        switch (state)
        {
            case State.Wait:
                if (stageNum == 5)
                {

                }
                else
                {
                    if (LevelCounter == 1&&BuffSystem.activeBuffCount-1<stageNum)
                    {
                        //Debug.Log("Choose a buff");
                        if (funcCheck3 == false)
                        {
                            eventManager.SelectingBuff();
                            funcCheck3 = true;
                        }

                    }
                    else if (LevelCounter == 5&&stageNum==0)
                    {
                        Teleporter.SetActive(true);
                    }
                    else if (LevelCounter == 6 && stageNum == 1)
                    {
                        Teleporter.SetActive(true);
                    }
                    else if (LevelCounter == 7 && stageNum == 2)
                    {
                        Teleporter.SetActive(true);
                    }
                    else if (LevelCounter == 8 && stageNum == 3)
                    {
                        Teleporter.SetActive(true);
                    }
                    else if (LevelCounter == 9 && stageNum == 4)
                    {
                        Teleporter.SetActive(true);
                    }
                    else
                    {
                        StartCoroutine(EventDelayer(1f, () => {
                            state = State.StartOfTheLevel;

                        }));
                    }
                }
                
                break;
            case State.StartOfTheLevel:
                if (funcCheck1 == false)
                {
                    SpawnEnemy();
                    funcCheck1 = true;
                }

                state = State.InLevel;
                break;
            case State.InLevel:
                if (EnemyCounter == 0)
                {
                    if(funcCheck2== false)
                    {
                        LevelCounter++;
                        lvlCounter = LevelCounter;
                        funcCheck2 = true;
                    }
                    
                    state = State.EndOfTheLevel;
                }

                break;
            case State.EndOfTheLevel:
                SaveGame();
                funcCheck1 = false;
                funcCheck2 = false;
                funcCheck3= false;
                buffTaken = false;
                //savebleInfo.Score = PointCounter;
                //savebleInfo.Coins += PointCounter;
                //FileHandler.SaveToJson<SavebleInfo>(savebleInfo, "SaveableInfo.json");
                
                state = State.Wait;
                break;
            
        }

    }

    private void SpawnEnemy()
    {
        //spawnedZombieList = new List<GameObject>();
        switch (LevelCounter)
        {
            case 1:
                //2
                for (int x = 0; x < 2; x++)
                {
                    GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }
                break;
            case 2:
                //5
                for (int x = 0; x < 5; x++)
                {
                    GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }
                break;
            case 3:
                //8
                for (int x = 0; x < 8; x++)
                {
                    GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }
                break;
            case 4:
                //11
                if (stageNum == 4)
                {
                    GameObject spawnedSoldier= Instantiate(BossZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }
                else
                {
                    for (int x = 0; x < 11; x++)
                    {
                        GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                        spawnedZombieList.Add(spawnedSoldier);
                        spawnedCounter++;
                    }
                }
                
                break;
            case 5:
                //15
                for (int x = 0; x < 15; x++)
                {
                    GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }
                break;
            case 6:
                //20
                for (int x = 0; x < 20; x++)
                {
                    GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }
                break;
            case 7:
                //25
                for (int x = 0; x < 25; x++)
                {
                    GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }
                break;
            case 8:
                //30
                if (stageNum == 4)
                {
                    GameObject spawnedSoldier = Instantiate(BossZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }
                /*else
                {
                    for (int x = 0; x < 11; x++)
                    {
                        GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                        spawnedZombieList.Add(spawnedSoldier);
                        spawnedCounter++;
                    }
                }
                for (int x = 0; x < 30; x++)
                {
                    GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }*/
                break;
            case >= 9:
                for (int x = 0; x < 40; x++)
                {
                    GameObject spawnedSoldier = Instantiate(ZombiePrefab, SpawnLoc[0]);
                    spawnedZombieList.Add(spawnedSoldier);
                    spawnedCounter++;
                }
                break;
        }
        EnemyCounter = spawnedCounter;
    }

    
    public void ContinueGame()
    {
        StartCoroutine(EventDelayer(1f, () => {
            state = State.StartOfTheLevel;

        }));
    }
    
    public void SaveGame()
    {
        gameData = new GameData(this);
        SaveSystem.SaveToJSON<GameData>(gameData, gameDataFileName);
    }

    public void PlayerDied()
    {
        OnARun = false;
        LevelCounter= 0;
    }

    IEnumerator EventDelayer(float delay, Action onActionComplete)
    {
        yield return new WaitForSeconds(delay);
        onActionComplete();
    }
}
