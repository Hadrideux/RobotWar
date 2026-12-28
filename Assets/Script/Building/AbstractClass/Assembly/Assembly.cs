using UnityEngine;
using UnityEngine.Rendering;
public class Assembly : ABuildClass
{
    #region ATTRIBUTS
    [Header("Debug")]
    [SerializeField] protected bool isProductionEnabled = false;

    [Space(5), Header("Component")]
    [SerializeField] private ProductionComponent productionComponent = null;

    [Space(5), Header("Unit Production")]
    [SerializeField] protected AUnitClass unitAssembled = null;
    [Space(2)]
    [SerializeField] protected AUnitClass[] unitProductibleList = null;

    [Space(5), Header("Production Status")]
    [SerializeField] protected float productionTime = 0f; 

    [SerializeField] protected Transform spawner = null;
    [SerializeField] protected Transform unitContainer = null;
    #endregion

    #region PROPERTY
    public AUnitClass UnitAssembled
    {
        get => unitAssembled;
        set
        {
            unitAssembled = value;
            productionComponent.InitCompo(value.UnitData.ProductionTime);
        }
    }

    public AUnitClass[] UnitProductibleList => unitProductibleList;
    #endregion

    #region METHODE
    #region MONO
    protected override void Start()
    {
        base.Start();

        if (unitAssembled != null)
            productionComponent.InitCompo(unitAssembled.UnitData.ProductionTime);
    }
    void Update()
    {
        if (gameManager.CurrentGameState != EGameState.PLAY)
            return;

        if (isProductionEnabled)
        {
            if (productionComponent.IsProductionStart == false)
            {
                TryStartProduction();
            }

            if (productionComponent.IsProductionStart && productionComponent.ProductionTimer())
            {
                productionComponent.IsProductionStart = false;

                SpawnUnitProduction(unitAssembled);
            }
        }
    }
    #endregion MONO

    #region ABSTRACT
    protected override void BuildDestroyed()
    {
        Destroy(gameObject);
    }
    #endregion ABSTRACT
    private void TryStartProduction()
    {
        if (UnitAssembled == null)
            return;

        if (UnitAssembled.UnitData.RequisitionCost <= requisitionFaction.RequisitionStock)
        {
            productionComponent.IsProductionStart = true;
            requisitionFaction.RequisitionStock -= UnitAssembled.UnitData.RequisitionCost;
        }
    }
    public void SpawnUnitProduction(AUnitClass spawnUnit)
    {
        AUnitClass unit = Instantiate(spawnUnit, spawner.position, Quaternion.identity, unitContainer);
        unit.FactionObject = buildFaction;

        UnitManager.Instance.UnitProduced(unit);
    }
    #endregion
}