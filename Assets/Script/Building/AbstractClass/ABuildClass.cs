using UnityEngine;

public abstract class ABuildClass : MonoBehaviour, ISelectable, ITargetableObject
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] protected RequisitionData requisitionFaction = null;
    [SerializeField] protected GameManager gameManager = null;

    [Header("Component")]
    [SerializeField] protected PlaceableObjectComponent placeableComponent = null;

    [SerializeField] protected GameObject selectionObject = null;

    [Header("Statistique")]
    [SerializeField] protected BuildData buildData = null;

    [SerializeField] protected float currentDurability = 0;
    [SerializeField] protected int currentArmor = 0;
    [SerializeField] protected bool isInvulnerable = false;
    [SerializeField] protected bool isTargetable = true;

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

    #endregion INTERFACE

    public ESelectableType SelectableType => ESelectableType.BUILDING;
    public EBuildType BuildType => buildType;

    public BuildData BuildData => buildData;
    public PlaceableObjectComponent PlaceableComponent => placeableComponent;
    public float CurrentDurability => currentDurability;

    public EFactionType FactionObject
    {
        get => buildFaction;
        set => buildFaction = value;
    }

    public GameObject TargetObject => gameObject;


    #endregion PROPERTY

    #region METHODE
    #region DEBUG
    public void ForceDestroy()
    {
        BuildDestroyed();
    }
    #endregion DEBUG
    #region MONO

    // Start is called before the first frame update
    protected virtual void Start()
    {
        requisitionFaction = RequisitionManager.Instance.GetRequisitionData(buildFaction);
        gameManager = GameManager.Instance;

        currentDurability = buildData.MaxDurability;
        currentArmor = buildData.Armor;

        buildType = buildData.BuildType;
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

    public void TakeDamage(AmmoData hitData)
    {
        switch (hitData.AmmoType)
        {
            case (EAmmoType.PHYSIQUE):
                DurabilityUpdate(hitData.Damage);

                break;

            default:
                break;
        }

        BuildManager.Instance.BuildignAttacked(this);
    }

    protected void DurabilityUpdate(float damage)
    {
        if (isInvulnerable)
            return;

        currentDurability -= Mathf.Clamp(damage, 0, buildData.MaxDurability);

        if (currentDurability <= 0)
        {
            BuildDestroyed();
        }
    }

    #endregion METHODE


}
