using UnityEngine;

public class WarehouseUIControl : ABuildingUIClass
{
    protected override void DisplayBuildingUI(ABuildClass build)
    {
        throw new System.NotImplementedException();
    }

    protected override bool IsMyBuilding(ABuildClass build)
    {
        return build is Warehouse;
    }
}
