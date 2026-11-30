using System;
using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuHUDController : MonoBehaviour
{
    #region ATTRIBUTS
    [SerializeField] private UIDocument systemHUD = null;
    private VisualElement mainMenuPanel = null;
    #endregion ATTRIBUTS

    #region METHODS
    #region MONO
    void Start()
    {
        GameManager.Instance.OnGameStateChange += GameStateAction;
        GameStateAction(GameManager.Instance.CurrentGameState);
    }
    void OnEnable()
    {
        mainMenuPanel = systemHUD.rootVisualElement.Q("MainMenuPanel");

        mainMenuPanel.Q<Button>("PlayGame").clicked += OnStartclicked;
        mainMenuPanel.Q<Button>("QuitGame").clicked += OnQuitClicked;
    }
    void OnDisable()
    {
        GameManager.Instance.OnGameStateChange -= GameStateAction;

        mainMenuPanel.Q<Button>("PlayGame").clicked -= OnStartclicked;
        mainMenuPanel.Q<Button>("QuitGame").clicked -= OnQuitClicked;
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnGameStateChange -= GameStateAction;
    }
    private void OnApplicationQuit()
    {
        GameManager.Instance.OnGameStateChange -= GameStateAction;
    }
    
    #endregion MONO
    private void GameStateAction(EGameState state)
    {
        switch (state)
        {
            case EGameState.PLAY:
                HandleMainMenuPanel(DisplayStyle.None);
                break;

            case EGameState.INMENU:
                HandleMainMenuPanel(DisplayStyle.Flex);
                break;

            default:
                HandleMainMenuPanel(DisplayStyle.None);
                break;
        }
    }

    private void HandleMainMenuPanel(DisplayStyle style)
    {
        mainMenuPanel.style.display = style;
    }

    private void OnStartclicked()
    {
        GameManager.Instance.OnGameState(EGameState.PLAY);
    }

    private void OnQuitClicked()
    {
        GameManager.Instance.OnGameState(EGameState.QUIT);
    }
    #endregion METHDOS


    
}
