using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{

    #region ATTRIBUTS
    private InputActionMap gameActionMap = null;
    private InputActionMap cameraActionMap = null;
    private InputActionMap gameStateMap = null;

    [Header("GameData")]
    [SerializeField] private EGameState currentGameState = EGameState.NONE;


    #endregion ATTRIBUTS
    #region PROPERTIES
    public InputActionMap GameActionMap => gameActionMap;
    public InputActionMap CameraActionMap => cameraActionMap;
    public InputActionMap GameStateMap => gameStateMap;
    public EGameState CurrentGameState => currentGameState;
    #endregion PROPERTIES

    #region EVENTS

    private event Action<EGameState> onGameStateChange = null;
    public event Action<EGameState> OnGameStateChange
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
    #region METHODS
    #region MONO
    protected override void Awake()
    {
        gameActionMap = InputSystem.actions.FindActionMap("GameAction");
        cameraActionMap = InputSystem.actions.FindActionMap("CameraAction");
        gameStateMap = InputSystem.actions.FindActionMap("GameState");
    }
    protected override void Start()
    {
        base.Start();

        HandleGameState(currentGameState);

        //SceneManager.LoadScene("GameScene");
    }

    #endregion MONO

    public void HandleGameState(EGameState state)
    {
        currentGameState = state;

        switch (state)
        {
            case EGameState.INMENU:
                gameActionMap.Disable();
                cameraActionMap.Disable();

                Time.timeScale = 0;
                break;

            case EGameState.PLAY:
                gameActionMap.Enable();
                cameraActionMap.Enable();

                Time.timeScale = 1;
                break;

            case EGameState.PAUSE:
                gameActionMap.Disable();

                Time.timeScale = 0;
                break;

            case EGameState.QUIT:
                Application.Quit();
                break;

            case EGameState.VICTORY:
                gameActionMap.Disable();

                Time.timeScale = 0;
                break;

            case EGameState.DEFEAT:
                gameActionMap.Disable();

                Time.timeScale = 0;
                break;

            default:
                break;
        }

        if (onGameStateChange != null)
        {
            onGameStateChange(state);
        }
    }
    #endregion METHODS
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
