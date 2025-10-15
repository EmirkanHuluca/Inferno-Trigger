using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuScript : MonoBehaviour
{
    public Button startButton;
    public Button armoryButton;
    public Button closeButton;
    public float animationDuration = 0.5f;
    public float spaceRatio = 0.3f;

    private Vector3 startButtonStartPos;
    private Vector3 armoryButtonStartPos;
    private Vector3 closeButtonStartPos;
    private Vector3 buttonEndPos;
    private float buttonHeight;

    public GameObject mainPanel;
    public GameObject upgradePanel;
    private BuffSystem buffSystem;

    public Button healthUButton;
    public Button bulletUButton;
    public Button meleeUButton;
    public Button upgradesCloseButton;
    public Transform coinIndýc;
    public bool gamePaused;
    public static bool GameIsPaused;
    [SerializeField] private GameObject pauseButton, pauseMenu,deadMenu;

    private static AsyncOperationHandle<SceneInstance> m_SceneLoadOpHandle;
    private void OnEnable()
    {
        
        Start();
    }
    private void OnDisable()
    {
        
    }
    private void Start()
    {
        GameIsPaused= false;
        Time.timeScale = 1f;
        // Store initial button positions
        if (gameObject.tag == "MenuPanel")
        {
            startButtonStartPos = startButton.transform.position;
            armoryButtonStartPos = armoryButton.transform.position;
            closeButtonStartPos = closeButton.transform.position;


            // Calculate button height and vertical spacing
            buttonHeight = startButton.GetComponent<RectTransform>().rect.height;
            float spaceBetweenButtons = buttonHeight * spaceRatio;

            // Calculate end position at the middle of the screen
            float middleX = Screen.width / 2f;
            float middleY = Screen.height / 2f;
            float totalButtonHeight = buttonHeight * 2f + spaceBetweenButtons;
            float startY = middleY + totalButtonHeight / 2f;
            buttonEndPos = new Vector3(1000, 750, 0f);

            // Move buttons to the initial position
            startButton.transform.position = startButtonStartPos - new Vector3(Screen.width, 0f, 0f);
            armoryButton.transform.position = armoryButtonStartPos - new Vector3(Screen.width, 0f, 0f);
            closeButton.transform.position = closeButtonStartPos - new Vector3(Screen.width, 0f, 0f);

            // Start button animation
            StartCoroutine(AnimateButtons(totalButtonHeight));
        }
        buffSystem= GameObject.Find("BuffSystemObject").GetComponent<BuffSystem>();

    }
    private void Update()
    {
        if (GameIsPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
        gamePaused = GameIsPaused;
    }

    public void StartGame()
    {
        Debug.Log("Starting the game...");
        // Add your game start logic here
        Loading.lastScene = SceneManager.GetActiveScene().name;
        LoadNextLevel();

    }

    public void CloseGame()
    {
        Debug.Log("Closing the game...");
        // Add your game close logic here
        Application.Quit();
    }
    public void BacktoMenu()
    {
        Time.timeScale = 1f;
        GameIsPaused = false;
        Loading.toMenu = true;
        Loading.lastScene = SceneManager.GetActiveScene().name;
        LoadNextLevel();
    }
    public void Resume()
    {
        Time.timeScale = 1f;
        GameIsPaused = false;
        pauseButton.SetActive(true);
        pauseMenu.SetActive(false);
    }
    public void Pause()
    {
        GameIsPaused = true;
        Time.timeScale = 0f;
        
        pauseButton.SetActive(false);
        pauseMenu.SetActive(true);
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        GameIsPaused = false;
        pauseButton.SetActive(true);
        deadMenu.SetActive(false);
        SceneManager.LoadScene(1);
    }
    
    public void OpenUpgrades()
    {
        buffSystem.RenewBuffData();
        upgradePanel.SetActive(true);
        mainPanel.SetActive(false);
        healthUButton=upgradePanel.transform.GetChild(3).GetComponent<Button>();
        bulletUButton= upgradePanel.transform.GetChild(4).GetComponent<Button>();
        meleeUButton= upgradePanel.transform.GetChild(5).GetComponent<Button>();
        coinIndýc = upgradePanel.transform.GetChild(7);
        upgradesCloseButton = upgradePanel.transform.GetChild(6).GetComponent<Button>();
        buffSystem.healthLevelIndýcatorGroup = upgradePanel.transform.GetChild(0).transform.GetChild(1);
        buffSystem.bulletLevelIndýcatorGroup = upgradePanel.transform.GetChild(1).transform.GetChild(1);
        buffSystem.meleeLevelIndicatorGroup = upgradePanel.transform.GetChild(2).transform.GetChild(1);
        buffSystem.UpdatUpgrades(buffSystem.healthLevelIndýcatorGroup, buffSystem.healthlvl);
        buffSystem.UpdatUpgrades(buffSystem.bulletLevelIndýcatorGroup, buffSystem.bulletlvl);
        buffSystem.UpdatUpgrades(buffSystem.meleeLevelIndicatorGroup, buffSystem.meleelvl);
        if (buffSystem.healthlvl < 10)
        {
            healthUButton.GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.ReturnPrice(buffSystem.healthlvl);
        }
        else
        {
            healthUButton.GetComponentInChildren<TextMeshProUGUI>().text = "Max";
        }
        if(buffSystem.bulletlvl< 10)
        {
            bulletUButton.GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.ReturnPrice(buffSystem.bulletlvl);
        }
        else
        {
            bulletUButton.GetComponentInChildren<TextMeshProUGUI>().text = "Max";
        }
        if(buffSystem.meleelvl< 10)
        {
            meleeUButton.GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.ReturnPrice(buffSystem.meleelvl);
        }
        else
        {
            meleeUButton.GetComponentInChildren<TextMeshProUGUI>().text = "Max";
        }
        
        
        
        coinIndýc.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.money;
        
        healthUButton.onClick.AddListener(() => {
            
            buffSystem.UpgradeHealth();
            if (buffSystem.healthlvl < 10)
            {
                healthUButton.GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.ReturnPrice(buffSystem.healthlvl);
            }
            else
            {
                healthUButton.GetComponentInChildren<TextMeshProUGUI>().text = "Max";
            }
            coinIndýc.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.money;
        });
        bulletUButton.onClick.AddListener(() => { 
            buffSystem.UpgradeGDamage();
            if (buffSystem.bulletlvl < 10)
            {
                bulletUButton.GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.ReturnPrice(buffSystem.bulletlvl);
            }
            else
            {
                bulletUButton.GetComponentInChildren<TextMeshProUGUI>().text = "Max";
            }
            coinIndýc.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.money;

        });
        meleeUButton.onClick.AddListener(() => { 
            buffSystem.UpgradeSDamage();
            if (buffSystem.meleelvl < 10)
            {
                meleeUButton.GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.ReturnPrice(buffSystem.meleelvl);
            }
            else
            {
                meleeUButton.GetComponentInChildren<TextMeshProUGUI>().text = "Max";
            }
            coinIndýc.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text = "" + buffSystem.money;

        });


    }
    
    public void CloseUpgrades()
    {
        buffSystem.SavePermaBuffs();
        healthUButton.onClick.RemoveAllListeners();
        bulletUButton.onClick.RemoveAllListeners();
        meleeUButton.onClick.RemoveAllListeners();
        upgradePanel.SetActive(false);
        mainPanel.SetActive(true);
    }


    public static void LoadNextLevel()
    {
        m_SceneLoadOpHandle = Addressables.LoadSceneAsync("LoadingScene", activateOnLoad: true);
    }
    /*private System.Collections.IEnumerator AnimateButtons(float totalButtonHeight)
    {
        float elapsedTime = 0f;
        while (elapsedTime < animationDuration)
        {
            float t = elapsedTime / animationDuration;
            startButton.transform.position = Vector3.Lerp(startButtonStartPos - new Vector3(Screen.width, 0f, 0f), buttonEndPos, t);
            closeButton.transform.position = Vector3.Lerp(closeButtonStartPos - new Vector3(Screen.width, 0f, 0f), buttonEndPos - new Vector3(0f, totalButtonHeight, 0f), t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        // Ensure the final position is set correctly
        startButton.transform.position = buttonEndPos;
        closeButton.transform.position = buttonEndPos - new Vector3(0f, totalButtonHeight, 0f);
    }*/
    private System.Collections.IEnumerator AnimateButtons(float totalButtonHeight)
    {
        float elapsedTime = 0f;
        while (elapsedTime < animationDuration)
        {
            float t = elapsedTime / animationDuration;

            // Calculate button positions
            Vector3 startButtonTargetPos = Vector3.Lerp(startButtonStartPos - new Vector3(Screen.width, 0f, 0f), buttonEndPos, t);
            Vector3 armoryButtonTargetPos = Vector3.Lerp(armoryButtonStartPos + new Vector3(Screen.width, 0f, 0f), buttonEndPos - new Vector3(0f, totalButtonHeight, 0f), t);
            Vector3 closeButtonTargetPos = Vector3.Lerp(closeButtonStartPos + new Vector3(Screen.width, 0f, 0f), armoryButton.transform.position - new Vector3(0f, totalButtonHeight, 0f), t);

            // Set button positions
            startButton.transform.position = startButtonTargetPos;
            armoryButton.transform.position= armoryButtonTargetPos;
            closeButton.transform.position = closeButtonTargetPos;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the final position is set correctly
        startButton.transform.position = buttonEndPos;
        armoryButton.transform.position= buttonEndPos- new Vector3(0f, totalButtonHeight, 0f);
        closeButton.transform.position = armoryButton.transform.position - new Vector3(0f, totalButtonHeight, 0f);
        if (GameIsPaused)
        {
            Time.timeScale = 0f;
        }
    }
}