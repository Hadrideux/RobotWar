using System;
using UnityEngine;

public class BuilderSystemManager : Singleton<BuilderSystemManager>
{
    #region ATTRIBUTS
    [Header("Production")]
    [SerializeField] private ABuildClass selectedBuild = null;

    [Header("Mask interaction")]
    [SerializeField] private LayerMask placementmask = new LayerMask();
    [SerializeField] private LayerMask obstacleMask = new LayerMask();
    [SerializeField] private LayerMask specialBuild = new LayerMask();

    #endregion ATTRIBUTS

    #region PROPERTIES

    public LayerMask PlacementMask => placementmask;
    public LayerMask ObstacelMask => obstacleMask;

    public ABuildClass SelectedBuild
    {
        get => selectedBuild;
        set
        {
            selectedBuild = value;

            if (onBuildSelected != null)
            {
                onBuildSelected(value);
            }
        }
    }
    #endregion PROPERTIES

    #region EVENT

    private event Action<ABuildClass> onBuildSelected = null;
    public event Action<ABuildClass> OnBuildSelected
    {
        add
        {
            onBuildSelected -= value;
            onBuildSelected += value;
        }

        remove
        {
            onBuildSelected -= value;
        }
    }

    #endregion EVENT

    #region METHODES

    #region MONO
    protected override void Start()
    {
        base.Start();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
    #endregion MONO

    public SupplyTower FindTowerInZone(Vector3 point, EFactionType faction)
    {
        Collider[] col = Physics.OverlapSphere(point, 0.5f, specialBuild, QueryTriggerInteraction.Collide);

        SupplyTower closestTower = null;
        float closestDistance = float.MaxValue;

        foreach (Collider c in col)
        {
            SupplyTower tower = c.GetComponentInParent<SupplyTower>();

            if (tower == null || tower.FactionObject != faction) continue;

            float distance = (tower.transform.position - point).sqrMagnitude;

            if(distance < closestDistance)
            {
                closestTower = tower;
                closestDistance = distance;
            }

        }

        return closestTower;
    }
    #endregion METHODES
}