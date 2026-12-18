using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerInteraction : Singleton<PlayerInteraction>
{
    #region ATTRIBUTS
    private InputAction rightInteract = null;
    private InputAction leftInteract = null;
    private InputAction shiftedAction = null;
    private InputAction stopAction = null;
    private InputAction cancelAction = null;
    private InputAction pauseAction = null;

    [Header("Manager")]
    [SerializeField] private GameManager gameManager = null;
    [SerializeField] private BuilderSystemManager builderSystemManager = null;

    [Space(5)]
    [Header("Etat")]
    [SerializeField] private EPlayerState currentState = EPlayerState.NONE;
    [Space(5)]
    [Header("Mask interaction")]
    [SerializeField] private LayerMask selectionMask = new LayerMask();

    [SerializeField] private LayerMask orderMask = new LayerMask();

    [SerializeField] private bool isStartInWorld = false;

    #endregion ATTRIBUTS

    #region PROPERTIES
    public EPlayerState EPlayerState => currentState;
    #endregion PROPERTIES

    #region EVENT
    private event Action onConfirmPlacement = null;
    public event Action OnConfirmPlacement
    {
        add
        {
            onConfirmPlacement -= value;
            onConfirmPlacement += value;
        }

        remove
        {
            onConfirmPlacement -= value;
        }
    }

    private event Action onCancelAction = null;
    public event Action OnCancelAction
    {
        add
        {
            onCancelAction -= value;
            onCancelAction += value;
        }

        remove
        {
            onCancelAction -= value;
        }
    }

    private event Action<Vector2> onDragStarted = null;
    public event Action<Vector2> OnDragStarted
    {
        add
        {
            onDragStarted -= value;
            onDragStarted += value;
        }

        remove
        {
            onDragStarted -= value;
        }
    }
    private event Action<Vector2> onDragUpdate = null;
    public event Action<Vector2> OnDragUpdate
    {
        add
        {
            onDragUpdate -= value;
            onDragUpdate += value;
        }

        remove
        {
            onDragUpdate -= value;
        }
    }
    private event Action onDragReleased = null;
    public event Action OnDragReleased
    {
        add
        {
            onDragReleased -= value;
            onDragReleased += value;
        }

        remove
        {
            onDragReleased -= value;
        }
    }

    private event Action<RaycastHit> onExecuteOrder = null;
    public event Action<RaycastHit> OnExecuteOrder
    {
        add
        {
            onExecuteOrder -= value;
            onExecuteOrder += value;
        }
        remove
        {
            onExecuteOrder -= value;
        }
    }

    private event Action<RaycastHit, bool> onGameObjectSelected = null;
    public event Action<RaycastHit, bool> OnGameObjectSelected
    {
        add
        {
            onGameObjectSelected -= value;
            onGameObjectSelected += value;
        }
        remove
        {
            onGameObjectSelected -= value;
        }
    }

    #endregion EVENT

    #region METHODS
    #region MONO
    protected override void Awake()
    {
        gameManager = GameManager.Instance;
        gameManager.OnGameStateChange += HandleAvailableActionGameState;

        builderSystemManager = BuilderSystemManager.Instance;        
    }
    protected override void Start()
    {
        base.Start();

        rightInteract = gameManager.GameActionMap.FindAction("RightInteract");
        leftInteract = gameManager.GameActionMap.FindAction("LeftInteract");
        shiftedAction = gameManager.GameActionMap.FindAction("ShiftedAction");
        stopAction = gameManager.GameActionMap.FindAction("StopAction");

        cancelAction = gameManager.GameStateMap.FindAction("CancelAction");
        pauseAction = gameManager.GameStateMap.FindAction("Pause");
    }
    protected override void Update()
    {
        switch (gameManager.CurrentGameState)
        {
            case EGameState.PLAY:
                PlayerInput();
                OrderInput();
                break;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        gameManager.OnGameStateChange -= HandleAvailableActionGameState;
    }

    void OnApplicationQuit()
    {
        gameManager.OnGameStateChange -= HandleAvailableActionGameState;
    }
    #endregion MONO

    public void ChangePlayerState(EPlayerState newState)
    {
        currentState = newState;
    }

    public RaycastHit GetMouseWorlPosition(LayerMask interactionMask)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit raycastHit, 5000f, interactionMask))
        {
            return raycastHit;
        }
        else
        {
            return new RaycastHit();
        }
    }
    private void HandlePlayerState(EPlayerState state)
    {
        switch (state)
        {
            case EPlayerState.COMMAND:
                isStartInWorld = true;

                if (onDragStarted != null)
                {
                    onDragStarted(Input.mousePosition);
                }

                SelectionInput();
                break;
            case EPlayerState.CONSTURCTION:
                isStartInWorld = false;

                if (onConfirmPlacement != null)
                {
                    onConfirmPlacement();
                }
                break;
            default:
                break;
        }
    }
    private void PlayerInput()
    {
        if (leftInteract.WasPressedThisFrame())
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                isStartInWorld = false;
                return;
            }

            HandlePlayerState(currentState);
        }
        else if (leftInteract.IsPressed() && currentState == EPlayerState.COMMAND && isStartInWorld)
        {
            if (onDragUpdate != null)
            {
                onDragUpdate(Input.mousePosition);
            }
        }
        else if (leftInteract.WasReleasedThisFrame() && currentState == EPlayerState.COMMAND && isStartInWorld)
        {
            if (onDragReleased != null)
            {
                onDragReleased();
            }
        }

        if (cancelAction.WasPressedThisFrame())
        {
            CancelPlayerAction();
        }

        if (pauseAction.WasPressedThisFrame())
        {
            gameManager.HandleGameState(EGameState.PAUSE);
        }
    }

    private void OrderInput()
    {
        if (rightInteract.WasPressedThisFrame() && currentState == EPlayerState.COMMAND)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            RaycastHit hit = GetMouseWorlPosition(orderMask);

            if (onExecuteOrder != null && hit.collider != null)
            {
                onExecuteOrder(hit);
            }
        }

        if (stopAction.WasPressedThisFrame())
        {
            if (onExecuteOrder != null)
            {
                onExecuteOrder(new RaycastHit());
            }
        }
    }

    private void SelectionInput()
    {
        RaycastHit hit = GetMouseWorlPosition(selectionMask);

        if (hit.collider != null)
        {
            if (shiftedAction.IsPressed())
            {
                //Shift clicked
                if (onGameObjectSelected != null)
                {
                    onGameObjectSelected(hit, true);
                }
            }
            else
            {
                //Normal clicked
                if (onGameObjectSelected != null)
                {
                    onGameObjectSelected(hit, false);
                }
            }
        }
    }

    private void CancelPlayerAction()
    {
        currentState = EPlayerState.COMMAND;

        if (onCancelAction != null)
        {
            onCancelAction();
        }

    }

    private void HandleAvailableActionGameState(EGameState state)
    {
        switch (state)
        {
            case EGameState.PAUSE:
                if (onDragReleased != null)
                {
                    isStartInWorld = false;
                    onDragReleased();
                }

                builderSystemManager.SelectedBuild = null;

                CancelPlayerAction();
                break;

            default:
                break;
        }
    }
    #endregion METHODS
}

public enum EPlayerState
{
    NONE,
    CONSTURCTION,
    COMMAND
}
