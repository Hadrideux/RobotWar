using UnityEngine;

public class AttackState : AUnitState
{
    [SerializeField] private GameObject currentTarget = null;
    

    public AttackState(GameObject target)
    {
        currentTarget = target;
    }

    public override void Enter(AUnitClass unit)
    {
        unit.NavMeshAgent.SetDestination(currentTarget.transform.position);
    }

    public override void Update(AUnitClass unit)
    {
        if (currentTarget == null)
        {
            unit.NavMeshAgent.ResetPath();
            unit.ChangeState(new IdleState());
            return;
        }
        else
        {
            float targetDistance = Vector3.Distance(currentTarget.transform.position, unit.transform.position);

            if (targetDistance <= unit.UnitData.AttackRange)
            {
                if (unit.NavMeshAgent.isStopped == false)
                    unit.NavMeshAgent.ResetPath();

                unit.TargetUnit(currentTarget);
            }
            else
            {
                unit.NavMeshAgent.SetDestination(currentTarget.transform.position);

                unit.TargetOnMove();
            }
        }
    }

    public override void Exit(AUnitClass unit)
    {
    }
}