using UnityEngine;
using UnityEngine.AI;

public abstract class AUnitClass : MonoBehaviour, ISelectable, IOrderReceiver, ITargetableObject
{
    #region ATTRIBUTS
    [Header("Body")]
    [SerializeField] protected NavMeshAgent navMeshAgent = null;

    [SerializeField] protected GameObject turretBody = null;
    [SerializeField] protected Transform spawnShellPoint = null;

    [SerializeField] protected GameObject selectionObject = null;

    [Header("Statistique")]
    [SerializeField] protected UnitData unitData = null;

    [SerializeField] protected float currentHealth = 0;
    [SerializeField] protected int currentArmor = 0;
    [SerializeField] protected float currentSpeed = 0;

    [SerializeField] protected EFactionType unitFaction = EFactionType.NONE;

    [Header("Order Data")]
    [SerializeReference] protected OrderData currentOrder = null;
    [SerializeReference] protected AUnitState currentState = null;

    [Header("Ammo")]
    [SerializeField] protected ShellController shellController = null;
    [SerializeField] protected float reloading = 0f;

    [Header("Component")]
    [SerializeField] protected EffectComponent effectComponent = null;
    [SerializeField] protected ScanningComponent scanningComponent = null;

    [Header("Unit Debug")]
    [SerializeField] protected bool isFreezeUnit = false;
    #endregion ATTRIBUTS

    #region PROPERTIES
    public UnitData UnitData => unitData;
    public ShellController ShellController => shellController;
    public NavMeshAgent NavMeshAgent => navMeshAgent;
    public EffectComponent EffectComponent => effectComponent;
    public ScanningComponent ScanningComponent => scanningComponent;

    public float CurrentHealth
    {
        get => currentHealth;
        set => currentHealth = Mathf.Clamp(value, 0, unitData.MaxHealth);
    }

    public ESelectableType SelectableType => ESelectableType.UNIT;
    public EFactionType FactionObject
    {
        get => unitFaction;
        set => unitFaction = value;
    }
    public EFactionType SelectionFaction => unitFaction;

    public GameObject TargetObject
    {
        get => gameObject;
    }

    public AUnitState CurrenState
    {
        get => currentState;
        set => currentState = value;
    }

    public bool IsTargetable => true;


    #endregion PROPERTIES

    #region METHODE
    #region MONO
    void Start()
    {
        InitUnit();

        if(currentState == null)
        {
            ChangeState(new IdleState());
        }
    }

    void Update()
    {
        if (isFreezeUnit)
            return;

        if (reloading > 0)
        {
            reloading -= Time.deltaTime;
        }

        if (currentState != null)
        {
            currentState.Update(this);
        }
    }

    void OnDestroy()
    {
        
    }
    #endregion MONO
    #region INTERFACE
    public void Select()
    {
        selectionObject.SetActive(true);
    }

    public void Deselect()
    {
        selectionObject.SetActive(false);
    }

    public void ReceiveOrder(OrderData order)
    {
        if (isFreezeUnit)
            return;

        currentOrder = order;

        switch (order.OrderType)
        {
            case EOrderType.MOVETO:
                ChangeState(new MovingState(order.OrderDestination));
                break;

            case EOrderType.ATTACK:
                ChangeState(new AttackState(order.OrderTarget.TargetObject));
                break;

            case EOrderType.AUTONOMOUS:
                break;

            case EOrderType.STOP:
                ChangeState(new IdleState());
                currentOrder = null;
                break;

            default:
                break;
        }
    }
    #endregion
    #region ABSTRACT METHODE
    //Gestion dégat reçu par l'unité
    abstract public void TakeDamage(AmmoData hitData);
    #endregion ABSTRACT METHODE
    public void HealthUpdate(float damage)
    {
        currentHealth -= Mathf.Clamp(damage, 0, unitData.MaxHealth);
    }

    public void InitUnit()
    {
        navMeshAgent.speed = unitData.MaxSpeed;
        currentHealth = unitData.MaxHealth;
        currentArmor = unitData.Armor;

        UnitManager.Instance.UnitRegistering(this);
    }

    public void UnitKilled()
    {
        UnitManager.Instance.UnitDestroyed(this);
        Destroy(gameObject);
    }

    public void TargetUnit(GameObject target)
    {
        TurnTurret(target);
    }
    public void TurnTurret(GameObject target)
    {
        Vector3 dirTarget = target.transform.position;

        Vector3 facingTarget = turretBody.transform.forward;
        Vector3 toTarget = (dirTarget - turretBody.transform.position).normalized;

        float dot = Vector3.Dot(facingTarget, toTarget);
        float angle = Mathf.Acos(dot) * Mathf.Rad2Deg;

        turretBody.transform.rotation = Quaternion.RotateTowards(turretBody.transform.rotation, Quaternion.LookRotation(toTarget), 90 * Time.deltaTime);

        if (angle <= 0.25)
        {
            Fire(target);
        }
    }
    public void Fire(GameObject target)
    {
        if (reloading <= 0)
        {
            ShellController shell = Instantiate(shellController, spawnShellPoint.position, Quaternion.identity);
            shell.SetDirection(target.transform.position);
            shell.ShellFaction = unitFaction;

            reloading = ShellController.AmmoData.ReloadTime;
        }
    }

    public void ChangeState(AUnitState newState)
    {
        if (currentState != null)
        {
            currentState.Exit(this);
        }

        currentState = newState;
        currentState.Enter(this);
    }
    #endregion METHODE
}