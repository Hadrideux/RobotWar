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

    [Header("Manager")]
    [SerializeField] private GameManager gameManager = null;
    [SerializeField] private BuilderSystemManager builderSystemManager = null;

    [Space(5)]
    [Header("Etat")]
    [SerializeField] private EPlayerState currentState = EPlayerState.NONE;
    [Space(5)]
    [Header("Mask interaction")]
    [SerializeField] private LayerMask interactionMask = new LayerMask();
    [SerializeField] private LayerMask orderMask = new LayerMask();

    [SerializeField] private bool isStartInWorld = false;

    #endregion ATTRIBUTS

    #region PROPERTIES
    public LayerMask GroundMask => orderMask;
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

    #region MONO

    protected override void OnEnable()
    {
        //InputSystem.actions.FindActionMap("GameAction").Disable();
    }
    protected override void Start()
    {
        base.Start();

        gameManager = GameManager.Instance;
        gameManager.OnGameStateChange += HandleAvailableActionGameState;

        builderSystemManager = BuilderSystemManager.Instance;

        rightInteract = InputSystem.actions.FindAction("GameAction/RightInteract");
        leftInteract = InputSystem.actions.FindAction("GameAction/LeftInteract");
        shiftedAction = InputSystem.actions.FindAction("GameAction/ShiftedAction");
        stopAction = InputSystem.actions.FindAction("GameAction/StopAction");

        cancelAction = InputSystem.actions.FindAction("GameState/CancelAction");
    }
    protected override void Update()
    {
        switch(GameManager.Instance.CurrentGameState)
        {
            case EGameState.PLAY:
                InputSystem.actions.FindActionMap("GameAction").Enable();
                PlayerInput();
                OrderInput();
                break;

            default:
                InputSystem.actions.FindActionMap("GameAction").Disable();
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

    #region METHODE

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

                InputSystem.actions.FindActionMap("GameAction").Enable();

                if (onDragStarted != null)
                {
                    onDragStarted(Input.mousePosition);
                }

                SelectionInput();
                break;
            case EPlayerState.CONSTURCTION:
                isStartInWorld = false;

                currentState = EPlayerState.COMMAND;

                InputSystem.actions.FindActionMap("GameAction").Disable();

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
        RaycastHit hit = GetMouseWorlPosition(interactionMask);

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
        switch(state)
        {
            case EGameState.PAUSE:
                if (onDragReleased != null)
                {
                    isStartInWorld = false;
                    onDragReleased();
                }

                builderSystemManager.BuildCanceled();

                CancelPlayerAction();
                break;

            default:
                break;
        }
    }
    #endregion METHODE
}

public enum EPlayerState
{
    NONE,
    CONSTURCTION,
    COMMAND
}
