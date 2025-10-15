using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public bool onArun;
    public int stageLvl;
    public int inStageLvl;

    public GameData(GameManager gameManager)
    {
        onArun = gameManager.OnARun;

        stageLvl = gameManager.stageNum;
        inStageLvl = gameManager.LevelCounter;
    }
}
