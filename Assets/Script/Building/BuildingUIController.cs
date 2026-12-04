using UnityEngine;
using UnityEngine.UIElements;

public class BuildingUIController : MonoBehaviour
{
    #region ATTRIBUTS
    private VisualElement buildControlUI = null;

    [Header("Manager")]
    [SerializeField] private SelectableManager selectableManager = null;

    [Space(5)]
    [Header("HUD")]
    [SerializeField] private UIDocument HUDInterface = null;
    #endregion ATTRIBUTS

    #region MONO
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectableManager = SelectableManager.Instance;

        selectableManager.OnBuildingSelected += OpenBuildingUI;
        selectableManager.OnSelectionCleared += CloseBuildingUI;
        selectableManager.OnUnitSelected += CloseBuildingUI;

        buildControlUI = HUDInterface.rootVisualElement.Q("BuildingControlUI");
        CloseBuildingUI();
    }

    private void OnDestroy()
    {
        selectableManager.OnBuildingSelected -= OpenBuildingUI;
        selectableManager.OnSelectionCleared -= CloseBuildingUI;
        selectableManager.OnUnitSelected -= CloseBuildingUI;
    }
    private void OnApplicationQuit()
    {
        selectableManager.OnBuildingSelected -= OpenBuildingUI;
        selectableManager.OnSelectionCleared -= CloseBuildingUI;
        selectableManager.OnUnitSelected -= CloseBuildingUI;
    }
    #endregion MONO

    private void OpenBuildingUI(ABuildClass build)
    { 
        switch (build.BuildType)
        {
            case EBuildType.ASSEMBLY:
                buildControlUI.style.display = DisplayStyle.Flex;
                DisplayFactoryUI(build);
                break;
            case EBuildType.SUPPLY:
                CloseBuildingUI();
                break;
            default:
                CloseBuildingUI();
                break;
        }

    }
    private void CloseBuildingUI()
    {
        buildControlUI.style.display = DisplayStyle.None;
    }

    public void AssemblyProductionSelect(AUnitClass unit)
    {
        foreach (ISelectable selectable in selectableManager.SelectableObj)
        {
            Assembly assembly = selectable as Assembly;
            
            if(assembly != null)
            {
                assembly.UnitAssembled = unit;
                DisplayFactoryUI(assembly);
            }
        }
    }

    private void DisplayFactoryUI(ABuildClass build)
    {

        Assembly assembly = build as Assembly;

        buildControlUI.Q<Label>("BuildName").text = assembly.BuildData.BuildName;
        buildControlUI.Q<Label>("BuildDurability").text = $"Durability : {assembly.CurrentDurability}";
        buildControlUI.Q<Label>("BuildArmor").text = $"Armor : {assembly.BuildData.Armor}";

        if (assembly.UnitAssembled != null)
        {
            buildControlUI.Q<Image>("UnitProduct").sprite = assembly.UnitAssembled.UnitData.UnitIcon;
            buildControlUI.Q<Label>("ProductTime").text = $"Duration : {assembly.UnitAssembled.UnitData.ProductionTime.ToString()}";
            buildControlUI.Q<Label>("ProductCost").text = $"Cost : { assembly.UnitAssembled.UnitData.RequisitionCost.ToString()}";
        }
        else
        {
            buildControlUI.Q<Image>("UnitProduct").sprite = null;
            buildControlUI.Q<Label>("ProductTime").text = "Duration :";
            buildControlUI.Q<Label>("ProductCost").text = "Cost :";
        }
        //root.Q<ProgressBar>("TimeRemaining");
    }
}
