using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerInteraction : Singleton<PlayerInteraction>
{
    #region ATTRIBUTS

    //private InputAction  = null;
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
    protected override void Start()
    {
        base.Start();

        GameManager.Instance.OnGameStateChange += HandleAvailableActionGameState;


    }
    protected override void Update()
    {
        if(GameManager.Instance.CurrentGameState == EGameState.PLAY)
        {
           PlayerInput();
           OrderInput(); 
        }        
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        GameManager.Instance.OnGameStateChange -= HandleAvailableActionGameState;
    }

    void OnApplicationQuit()
    {
        GameManager.Instance.OnGameStateChange -= HandleAvailableActionGameState;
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

    private void PlayerInput()
    {       
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                isStartInWorld = false;
                return;
            }

            switch (currentState)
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
                    currentState = EPlayerState.COMMAND;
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
        else if (Input.GetMouseButton(0) && currentState == EPlayerState.COMMAND && isStartInWorld)
        {
            if (onDragUpdate != null)
            {
                onDragUpdate(Input.mousePosition);
            }
        }
        else if (Input.GetMouseButtonUp(0) && currentState == EPlayerState.COMMAND && isStartInWorld)
        {
            if (onDragReleased != null)
            {
                onDragReleased();
            }
        }

        if (Input.GetMouseButtonDown(2))
        {
            CancelPlayerAction();
        }
    }

    private void OrderInput()
    {
        if (Input.GetMouseButtonDown(1) && currentState == EPlayerState.COMMAND)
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

        if (Input.GetKeyDown(KeyCode.W))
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
            if (Input.GetKey(KeyCode.LeftShift))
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
                BuilderSystemManager.Instance.BuildCanceled();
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
