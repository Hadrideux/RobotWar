using UnityEngine;
using UnityEngine.AI;

public abstract class AUnitClass : MonoBehaviour, ISelectable, IOrderReceiver, ITargetableObject, IDamageable
{
    #region ATTRIBUTS
    [SerializeField] protected EFactionType unitFaction = EFactionType.NONE;
    [SerializeField] protected NavMeshAgent navMeshAgent = null;
    [SerializeField] protected GameObject selectionObject = null;

    [Space(5), Header("Unit Debug")]
    [SerializeField] protected bool isFreezeUnit = false;

    [Space(5), Header("Manager")]
    [SerializeField] protected UnitManager unitManager = null;

    [Space(5), Header("Statistique")]
    [SerializeField] protected UnitData unitData = null;
    [SerializeField] protected float currentSpeed = 0;

    [Space(5), Header("Component")]
    [SerializeField] protected EffectComponent effectComponent = null;
    [SerializeField] protected ScanningComponent scanningComponent = null;
    [SerializeField] protected HealthComponnent healthComponent = null;
    [SerializeField] protected TurretComponent turretComponent = null;

    [Space(5), Header("Order Data")]
    [SerializeReference] protected OrderData currentOrder = null;
    [SerializeReference] protected AUnitState currentState = null;
    [Space(2)]
    [SerializeField] private GameObject firstScannedTarget = null;
    #endregion ATTRIBUTS

    #region PROPERTIES
    public UnitData UnitData => unitData;
    
    public NavMeshAgent NavMeshAgent => navMeshAgent;
    public EffectComponent EffectComponent => effectComponent;
    public ScanningComponent ScanningComponent => scanningComponent;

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
    void Awake()
    {
        InitUnit();
        healthComponent.InitCompo(unitData.MaxHealth, unitData.Armor);
    }
    void Start()
    {
        unitManager = UnitManager.Instance;
        unitManager.UnitRegistering(this);

        if (currentState == null)
        {
            ChangeState(new IdleState());
        }
    }

    void Update()
    {
        if (isFreezeUnit)
            return;

        if (currentState != null)
        {
            currentState.Update(this);
        }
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

    public void TakeDamage(AmmoData data)
    {
        switch (data.AmmoType)
        {
            case (EAmmoType.PHYSIQUE):
                healthComponent.CurrentHealth -= data.Damage;

                if (healthComponent.CurrentHealth <= 0)
                {
                    UnitKilled();
                }
                break;

            default:
                break;
        }
    }
    #endregion
    #region ABSTRACT METHODE
    #endregion ABSTRACT METHODE

    public void InitUnit()
    {
        navMeshAgent.speed = unitData.MaxSpeed;
        turretComponent.Unit = this;
    }

    public void UnitKilled()
    {
        unitManager.UnitDestroyed(this);
        Destroy(gameObject);
    }

    public void TargetUnit(GameObject target)
    {       
        turretComponent.AimAndFire(target);
    }
    public void TargetOnMove()
    {
        firstScannedTarget = scanningComponent.GetFirstTarget();

        if (firstScannedTarget != null)
        {
            TargetUnit(firstScannedTarget);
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