using UnityEngine;
using UnityEngine.UIElements;

public class ModuleIAUIController : ABuildingUIClass
{
    #region ATTRBITUS
    [Header("Manager")]
    [SerializeField] private NetworkManager networkManager = null;
    #endregion ATTRBITUS
    #region METHODS
    #region MONO
    protected override void Start()
    {
        base.Start();

        networkManager = NetworkManager.Instance;
    }

    private void Update()
    {
        buildUIControl.Q<ProgressBar>("NetworkCharge").value = networkManager.GetNetworkData(EFactionType.ALLY).PercentLoad * 100;
    }
    #endregion MONO
    #region ABSTRACT
    protected override void DisplayBuildingUI(ABuildClass build)
    {
        ModuleIA moduleIA = build as ModuleIA;

        buildUIControl.Q<Label>("NetworkAugment").text = "Network : 0 ";
        
    }

    protected override bool IsMyBuilding(ABuildClass build)
    {
        return build is ModuleIA;
    }
    #endregion ABSTRACT
    #endregion METHODS

}
