using System;
using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuHUDController : MonoBehaviour
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private GameManager gameManager = null;
    [SerializeField] private UIDocument systemHUD = null;
    private VisualElement mainMenuPanel = null;
    #endregion ATTRIBUTS

    #region METHODS
    #region MONO
    void Start()
    {
        gameManager = GameManager.Instance;

        gameManager.OnGameStateChange += GameStateAction;
        GameStateAction(gameManager.CurrentGameState);
    }
    void OnEnable()
    {
        mainMenuPanel = systemHUD.rootVisualElement.Q("MainMenuPanel");

        mainMenuPanel.Q<Button>("PlayGame").clicked += OnStartclicked;
        mainMenuPanel.Q<Button>("QuitGame").clicked += OnQuitClicked;
    }
    void OnDisable()
    {
        gameManager.OnGameStateChange -= GameStateAction;

        mainMenuPanel.Q<Button>("PlayGame").clicked -= OnStartclicked;
        mainMenuPanel.Q<Button>("QuitGame").clicked -= OnQuitClicked;
    }

    private void OnDestroy()
    {
        gameManager.OnGameStateChange -= GameStateAction;
    }
    private void OnApplicationQuit()
    {
        gameManager.OnGameStateChange -= GameStateAction;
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
        gameManager.OnGameState(EGameState.PLAY);
    }

    private void OnQuitClicked()
    {
        gameManager.OnGameState(EGameState.QUIT);
    }
    #endregion METHDOS


    
}
