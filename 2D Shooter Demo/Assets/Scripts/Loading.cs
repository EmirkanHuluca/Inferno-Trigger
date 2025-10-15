using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

public class Loading : MonoBehaviour
{
    public static string lastScene;
    public static bool toMenu;
    private static AsyncOperationHandle<SceneInstance> m_SceneLoadOpHandle;

    [SerializeField]
    private Slider m_LoadingSlider;

    [SerializeField]
    private GameObject m_PlayButton, m_LoadingText;

    private string targetScene;

    private void Awake()
    {
        SelectScene();
        StartCoroutine(loadNextLevel(targetScene));
    }
    private void SelectScene()
    {
        
        switch (lastScene)
        {
            case "MenuScene":
                if (BuffSystem.gamedata!=null)
                {
                    if (BuffSystem.gamedata.onArun == false)
                    {
                        targetScene = "Main";
                    }

                }
                else
                {
                    targetScene = "Main";
                }
                if(BuffSystem.gamedata != null)
                {
                    if (BuffSystem.gamedata.onArun == true) 
                    {
                        switch (BuffSystem.gamedata.stageLvl)
                        {
                            case 0:
                                targetScene = "Main";
                                break;
                            case 1:
                                targetScene = "Main 1";
                                break;

                            case 2:
                                targetScene = "Main 2";
                                break;

                            case 3:
                                targetScene = "Main 3";
                                break;

                            case 4:
                                targetScene = "Main 4";
                                break;
                        }
                    }
                    
                }
                break;

            case "Main":
                if (toMenu)
                {
                    targetScene = "MenuScene";
                    toMenu = false;
                }
                else
                {
                    targetScene = "Main 1";
                }
                break;

            case "Main 1":
                if (toMenu)
                {
                    targetScene = "MenuScene";
                    toMenu = false;
                }
                else
                {
                    targetScene = "Main 2";
                }
                break;

            case "Main 2":
                if (toMenu)
                {
                    targetScene = "MenuScene";
                    toMenu = false;
                }
                else
                {
                    targetScene = "Main 3";
                }
                break;

            case "Main 3":
                if (toMenu)
                {
                    targetScene = "MenuScene";
                    toMenu = false;
                }
                else
                {
                    targetScene = "Main 4";
                }
                break;

            case "Main 4":
                if (toMenu)
                {
                    targetScene = "MenuScene";
                    toMenu = false;
                }
                else
                {
                    targetScene = "Main 5";
                }
                break;
            case "Main 5":
                if (toMenu)
                {
                    targetScene = "MenuScene";
                    toMenu = false;
                }
                else
                {
                    targetScene = "MenuScene";
                    BuffSystem.gamedata = null;
                    BuffSystem.bData.activeRunBuffs= null;
                }

                break;



        }


        
        
    }
    private IEnumerator loadNextLevel(string level)
    {
        m_SceneLoadOpHandle = Addressables.LoadSceneAsync(level, activateOnLoad: true);

        while (!m_SceneLoadOpHandle.IsDone)
        {
            m_LoadingSlider.value = m_SceneLoadOpHandle.PercentComplete;

            if (m_SceneLoadOpHandle.PercentComplete >= 0.9f /*&& !m_PlayButton.activeInHierarchy*/)
                //m_PlayButton.SetActive(true);

            yield return null;
        }

        Debug.Log($"Loaded Level {level}");
    }

}