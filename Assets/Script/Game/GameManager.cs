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
    #region METHODS
    #region MONO
    protected override void Awake()
    {
        gameActionMap = InputSystem.actions.FindActionMap("GameAction");
        cameraActionMap = InputSystem.actions.FindActionMap("CameraAction");
    }
    protected override void Start()
    {
        base.Start();
    }

    #endregion MONO

    private void HandleGameState(EGameState state)
    {
        switch(state)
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
