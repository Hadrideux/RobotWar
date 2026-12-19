using UnityEngine;

public class Warehouse : ABuildClass
{
    [Header("Manager")]
    [SerializeField] private BuilderSystemManager builderManager = null;

    [Header("Linked Tower")]
    [SerializeField] private SupplyTower registeredTower = null;

    [Header("Stat")]
    [SerializeField] private int requisitionBonus = 0;

    #region METHODE
    #region DEBUG
    #endregion DEBUG
    #region MONO

    protected override void Start()
    {
        base.Start();

        builderManager = BuilderSystemManager.Instance;

        FindAndRegisterTower();

    }

    private void OnApplicationQuit()
    {
    }

    private void OnDestroy()
    {
        if (registeredTower != null)
            registeredTower.RemoveWarehouseBonus(requisitionBonus);
    }


    #endregion MONO
    #region ABSTRACT
    protected override void BuildDestroyed()
    {
        Destroy(gameObject);
    }
    #endregion ABSTRACT

    private void FindAndRegisterTower()
    {
        registeredTower = builderManager.FindTowerInZone(transform.position, ObjectFaction);

        if(registeredTower != null)
            registeredTower.AddWarehouseBonus(requisitionBonus);
    }


    #endregion METHODE    
}