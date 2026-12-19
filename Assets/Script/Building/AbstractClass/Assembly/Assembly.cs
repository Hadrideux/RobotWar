using UnityEngine;
public class Assembly : ABuildClass
{
    #region ATTRIBUTS

    [SerializeField] protected AUnitClass unitAssembled = null;
    [SerializeField] protected AUnitClass[] unitProductibleList = null;

    [SerializeField] protected float productionTime = 0f;

    [SerializeField] protected bool isProductionEnabled = false;
    [SerializeField] protected bool isProductionStart = false;

    [SerializeField] protected Transform spawner = null;
    [SerializeField] protected Transform unitContainer = null;
    #endregion

    #region PROPERTY
    public AUnitClass UnitAssembled
    {
        get => unitAssembled;
        set => unitAssembled = value;
    }

    public AUnitClass[] UnitProductibleList => unitProductibleList;
    #endregion

    #region METHODE
    #region MONO
    void Update()
    {
        if (gameManager.CurrentGameState != EGameState.PLAY)
            return;

        if (isProductionEnabled)
        {
            if (isProductionStart == false)
            {
                TryStartProduction();
            }

            if (isProductionStart)
            {
                if (productionTime >= UnitAssembled.UnitData.ProductionTime)
                {
                    productionTime = 0;
                    isProductionStart = false;

                    SpawnUnitProduction(unitAssembled);
                }
                else
                {
                    productionTime += Time.deltaTime;
                }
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
            isProductionStart = true;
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