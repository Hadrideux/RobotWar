using UnityEngine.UIElements;

public class AssemblyUIController : ABuildingUIClass
{
    #region ATTRIBUTS
    #endregion ATTRIBUTS

    #region METHODS
    #region MONO    

    private void Update()
    {
        //buildUIControl.Q<ProgressBar>("TimeRemaining").value = 
    }
    #endregion MONO
    #region ABSTRACT
    protected override bool IsMyBuilding(ABuildClass build)
    {
        return build is Assembly;
    }

    protected override void DisplayBuildingUI(ABuildClass build)
    {
        Assembly assembly = build as Assembly;

        if (assembly.UnitAssembled != null)
        {
            buildUIControl.Q<Image>("UnitProduct").sprite = assembly.UnitAssembled.UnitData.UnitIcon;
            buildUIControl.Q<Label>("ProductDuration").text = "Duration : " + assembly.UnitAssembled.UnitData.ProductionTime;
            buildUIControl.Q<Label>("ProductCost").text = "Cost : " + assembly.UnitAssembled.UnitData.RequisitionCost;
        }
        else
        {
            buildUIControl.Q<Image>("UnitProduct").sprite = null;
            buildUIControl.Q<Label>("ProductDuration").text = "Duration : 0";
            buildUIControl.Q<Label>("ProductCost").text = "Cost : 0";
        }
    }
    #endregion ABSTRACT
    public void AssemblyProductionSelect(AUnitClass unit)
    {
        foreach (ISelectable selectable in selectableManager.SelectableObj)
        {
            Assembly assembly = selectable as Assembly;

            if (assembly != null)
            {
                assembly.UnitAssembled = unit;
                DisplayBuildingUI(assembly);
            }
        }
    }
    #endregion METHODS

}
