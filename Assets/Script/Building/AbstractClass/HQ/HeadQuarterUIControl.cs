using UnityEngine;

public class HeadQuarterUIControl : ABuildingUIClass
{
    protected override void DisplayBuildingUI(ABuildClass build)
    {
        HeadQuarter HQ = build as HeadQuarter;


    }

    protected override bool IsMyBuilding(ABuildClass build)
    {
        return build is HeadQuarter;
    }

}
