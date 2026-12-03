using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : Singleton<GameManager>
{

    #region ATTRIBUTS
    private InputActionMap gameActionMap = null;
    private InputActionMap cameraActionMap = null;

    [Header("GameData")]
    [SerializeField] private EGameState currentGameState = EGameState.NONE;


    #endregion ATTRIBUTS
    #region PROPERTIES
    public InputActionMap GameActionMap => gameActionMap;
    public InputActionMap CameraActionMap => cameraActionMap;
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
    #region METHODES
    #region MONO
    protected override void Start()
    {
        base.Start();

        gameActionMap = InputSystem.actions.FindActionMap("GameAction");
        cameraActionMap = InputSystem.actions.FindActionMap("CameraAction");
    }

    #endregion MONO

    private void HandleGameState(EGameState state)
    {
        switch(state)
        {
            case EGameState.INMENU:
                Time.timeScale = 0;
                break;

            case EGameState.PLAY:
                Time.timeScale = 1;
                break;

            case EGameState.PAUSE:
                Time.timeScale = 0;
                break;
             
            case EGameState.RESTART:
                Time.timeScale = 1;
                break;

            case EGameState.QUIT:
                Application.Quit();
                break;

            case EGameState.VICTORY:
                Time.timeScale = 0;
                break;

            case EGameState.DEFEAT:
                Time.timeScale = 0;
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
    #endregion METHODES
}

public enum EGameState
{
    NONE,
    INMENU,
    PLAY,
    PAUSE,
    RESTART,
    QUIT,
    VICTORY,
    DEFEAT,

}
