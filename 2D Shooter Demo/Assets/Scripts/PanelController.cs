using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelController : MonoBehaviour
{
    
    [SerializeField] private GameObject pauseButton, pauseMenu, deadMenu,buffMenu;
    [SerializeField] private List<Button> buffButtonList;
    [SerializeField] private List<Sprite> spriteList;


    private EventManager eventManager;
    private void OnEnable()
    {
        EventManager.onPlayerDeath += PlayerDeadPanel;
        EventManager.onBuffSelect += BuffSelectPanel;
        
    }
    private void OnDisable()
    {
        EventManager.onPlayerDeath -= PlayerDeadPanel;
        EventManager.onBuffSelect -= BuffSelectPanel;
    }
    // Start is called before the first frame update
    void Start()
    {
        eventManager = GameObject.Find("GameManager").GetComponent<EventManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetBuffs(List<string> buffPool)
    {
        

        for (int x = 0; x < buffPool.Count; x++)
        {
            for (int y = 0; y < spriteList.Count; y++)
            {
                if (spriteList[y].name == buffPool[x])
                {
                    buffButtonList[x].transform.GetChild(0).GetComponent<Image>().sprite = spriteList[y];
                    int carrier = x;
                    buffButtonList[x].onClick.AddListener(() =>
                    {
                        Debug.Log("Chosen Buff: " + buffPool[carrier]);
                        eventManager.BuffSelected(buffPool[carrier],buffPool);
                        
                        ResumeGame();
                    });
                }
            }
        }
    }
    private void ResumeGame()
    {
        MenuScript.GameIsPaused = false;
        pauseButton.SetActive(true);
        buffMenu.SetActive(false);
        for(int l=0;l<buffButtonList.Count;l++)
        {
            buffButtonList[l].onClick.RemoveAllListeners();
        }
        
    }
    public void BuffSelectPanel(List<string>buffPool)
    {
        MenuScript.GameIsPaused = true;
        pauseButton.SetActive(false);
        buffMenu.SetActive(true);
        SetBuffs(buffPool);

    }
    public void PlayerDeadPanel()
    {
        //Time.timeScale = 0f;
        MenuScript.GameIsPaused = true;
        pauseButton.SetActive(false);
        deadMenu.SetActive(true);
    }
}
