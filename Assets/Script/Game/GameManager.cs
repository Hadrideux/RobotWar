using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : Singleton<GameManager>
{

    #region ATTRIBUTS
    [Header("MainMenu")]
    [SerializeField] private UIDocument MainMenu = null;
    private Button playGameButton = null;
    private Button quitGameButton = null;
    [Space(5)]
    [Header("PauseMenu")]
    [SerializeField] private UIDocument pauseMenu = null;
    private Button resumeButton = null;
    private Button pauseQuitButton = null;
    [Space(5)]
    [Header("GameResult")]
    [SerializeField] private UIDocument gameResultMenu = null;
    private Button restartButton = null;
    private Button quitGameResultButton= null;
    [Space(5)]
    [Header("GameData")]
    [SerializeField] private EGameState currentGameState = EGameState.NONE;
    #endregion ATTRIBUTS
    #region PROPERTIES

    #endregion PROPERTIES

    #region EVENTS

    private event Action<EGameState> onGameStateChange = null;
    public event Action<EGameState> OnGameStateChanged
    {
        add
        {
            onGameStateChange -= value;
            onGameStateChange += value;
        }
        remove
        {
            onGameStateChange -= value;
        }
    }

    #endregion EVENTS
    #region METHODES
    #region MONO
    protected override void OnEnable()
    {
        base.OnEnable();

        playGameButton = MainMenu.rootVisualElement.Q<Button>("PlayGame");
        playGameButton.clicked += PlayGame;

        quitGameButton = MainMenu.rootVisualElement.Q<Button>("QuitGame");
        quitGameButton.clicked += QuitGame;

        MainMenu.rootVisualElement.style.display = DisplayStyle.None;

        resumeButton = pauseMenu.rootVisualElement.Q<Button>("ResumeGame");
        resumeButton.clicked += ResumeGame;

        pauseQuitButton = pauseMenu.rootVisualElement.Q<Button>("QuitGame");
        pauseQuitButton.clicked += QuitGame;

        pauseMenu.rootVisualElement.style.display = DisplayStyle.None;

        restartButton = gameResultMenu.rootVisualElement.Q<Button>("RestartGame");
        restartButton.clicked += RestartGame;

        quitGameResultButton= gameResultMenu.rootVisualElement.Q<Button>("QuitGame");
        quitGameResultButton.clicked += QuitGame;

        gameResultMenu.rootVisualElement.style.display = DisplayStyle.None;

        Debug.Log(gameResultMenu.rootVisualElement.style.display);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        resumeButton.clicked -= ResumeGame;
        pauseQuitButton.clicked -= QuitGame;
        restartButton.clicked -= RestartGame;
        quitGameResultButton.clicked -= QuitGame;

    }
    protected override void Start()
    {
        base.Start();

        currentGameState = EGameState.INMENU;
    }

    #endregion MONO

    public void HandleGameState(EGameState state)
    {
        currentGameState = state;

        switch(currentGameState)
        {
            case EGameState.INMENU:
                break;

            case EGameState.PLAY:
                break;

            case EGameState.PAUSE:
                break;

            case EGameState.QUIT: 
                break;

            case EGameState.VICTORY:
                gameResultMenu.rootVisualElement.style.display = DisplayStyle.Flex;
                gameResultMenu.rootVisualElement.Q<Label>("GameResult").text = state.ToString();
                break;

            case EGameState.DEFEAT:
                gameResultMenu.rootVisualElement.style.display = DisplayStyle.Flex;
                gameResultMenu.rootVisualElement.Q<Label>("GameResult").text = state.ToString();
                break;
            
            default:
                break;
        }
    }

    public void OnGameState(EGameState state)
    {
        currentGameState = state;

        if (onGameStateChange != null)
        {
            onGameStateChange(state);
        }

        HandleGameState(state);
    }
    public void PlayGame()
    {
        GameManager.Instance.OnGameState(EGameState.PLAY);
    }

    private void RestartGame()
    {

    }
    private void ResumeGame()
    {

    }
    private void QuitGame()
    {
        Application.Quit();
    }
    #endregion METHODES
}

public enum EGameState
{
    NONE,
    INMENU,
    PLAY,
    PAUSE,
    QUIT,
    VICTORY,
    DEFEAT,

}
