using UnityEngine;

public abstract class ABuildClass : MonoBehaviour, ISelectable, ITargetableObject, IDamageable
{
    #region ATTRIBUTS
    [SerializeField] protected GameObject selectionObject = null;

    [Space(5), Header("Debug")]
    [SerializeField] protected bool isInvulnerable = false;
    [SerializeField] protected bool isTargetable = true;

    [Header("Manager")]
    [SerializeField] protected GameManager gameManager = null;
    [SerializeField] protected BuildManager buildManager = null;
    [SerializeField] protected RequisitionManager requisitionManager = null;

    [Header("Component")]
    [SerializeField] protected PlaceableObjectComponent placeableComponent = null;
    [SerializeField] protected HealthComponnent healthComponent = null;


    [Header("Statistique")]
    [SerializeField] protected BuildData buildData = null;
    [SerializeField] protected RequisitionData requisitionFaction = null;

    [Header("Buildding Type")]
    [SerializeField] protected EBuildType buildType = EBuildType.NONE;
    [SerializeField] protected EFactionType buildFaction = EFactionType.NONE;

    #endregion ATTRIBUTS

    #region PROPERTY
    #region INTERFACE 
    public EFactionType ObjectFaction
    {
        get => buildFaction;
        set => buildFaction = value;
    }
    public EFactionType SelectionFaction => buildFaction;

    public bool IsTargetable => isTargetable;
    public EFactionType FactionObject
    {
        get => buildFaction;
        set => buildFaction = value;
    }
    public GameObject TargetObject => gameObject;

    #endregion INTERFACE

    public ESelectableType SelectableType => ESelectableType.BUILDING;
    public EBuildType BuildType => buildType;

    public BuildData BuildData => buildData;
    public PlaceableObjectComponent PlaceableComponent => placeableComponent;
    public HealthComponnent HealthComponnent => healthComponent;
    #endregion PROPERTY

    #region METHODE
    #region DEBUG
    public void ForceDestroy()
    {
        BuildDestroyed();
    }
    #endregion DEBUG
    #region MONO

    protected virtual void Awake()
    {
        healthComponent.InitCompo(buildData.MaxDurability, buildData.Armor);

        buildType = buildData.BuildType;
    }
    // Start is called before the first frame update
    protected virtual void Start()
    {
        requisitionManager = RequisitionManager.Instance;
        gameManager = GameManager.Instance;
        buildManager = BuildManager.Instance;

        requisitionFaction = requisitionManager.GetRequisitionData(buildFaction);
    }


    #endregion MONO
    #region ABSTRACT
    abstract protected void BuildDestroyed();
    #endregion ABSTRACT
    #region INTERFACE
    public void Select()
    {
        selectionObject.SetActive(true);
    }

    public void Deselect()
    {
        selectionObject.SetActive(false);
    }
    #endregion

    public void TakeDamage(AmmoData data)
    {
        if (isInvulnerable)
            return;

        switch (data.AmmoType)
        {
            case (EAmmoType.PHYSIQUE):
                healthComponent.CurrentHealth -= data.Damage;

                if (healthComponent.CurrentHealth <= 0)
                {
                    BuildDestroyed();
                    return;
                }

                break;

            default:
                break;
        }

        buildManager.BuildignAttacked(this);
    }

    #endregion METHODE
}
