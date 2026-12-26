public class IdleState : AUnitState
{
    #region ATTRIBUTS
    
    #endregion ATTRIBUTS

    #region METHODS
    public override void Enter(AUnitClass unit)
    {
        unit.NavMeshAgent.ResetPath();
    }

    public override void Update(AUnitClass unit)
    {
        if (unit.ScanningComponent.TargetedObject.Count != 0)
        {
            unit.ChangeState(new AttackState(unit.ScanningComponent.TargetedObject[0].TargetObject));
        }
    }

    public override void Exit(AUnitClass unit)
    {
    }

    #endregion METHODS
}