using System.Collections.Generic;
using UnityEngine;

public class IADefenseController : MonoBehaviour
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private IAManager iaManager = null;
    [SerializeField] private Vector3 buildDefended = Vector3.zero;
    [SerializeField] private float spacingUnit = 4f;
    #endregion  ATTRIBUTS

    #region METHODES
    #region MONO
    // Use this for initialization
    void Start()
    {
        iaManager = IAManager.Instance;

        iaManager.OnDefend += LaunchDefense;
        iaManager.OnUnitJoinDefense += TransmitOrder;
    }

    void OnDestroy()
    {
        iaManager.OnDefend -= LaunchDefense;
        iaManager.OnUnitJoinDefense -= TransmitOrder;
    }
    private void OnApplicationQuit()
    {
        iaManager.OnDefend -= LaunchDefense;
        iaManager.OnUnitJoinDefense -= TransmitOrder;
    }
    #endregion MONO

    public void LaunchDefense(ABuildClass buildAttacked)
    {
        buildDefended = buildAttacked.transform.position;

        List<IOrderReceiver> receiver = new List<IOrderReceiver>();

        foreach (IOrderReceiver obj in iaManager.DefenseUnits)
        {
            if (obj != null)
            {
                receiver.Add(obj);
            }
        }

        List<Vector3> unitPoint = Library.UnitRepartitionPoint(buildDefended, receiver.Count, spacingUnit);

        for (int i = 0; i < receiver.Count; i++)
        {
            if (i < unitPoint.Count)
            {
                receiver[i].ReceiveOrder(new OrderData(EOrderType.MOVETO, unitPoint[i]));
            }
            else
            {
                receiver[i].ReceiveOrder(new OrderData(EOrderType.MOVETO, buildDefended));
            }
        }
    }

    public void TransmitOrder(AUnitClass unit)
    {
        List<Vector3> unitPoint = Library.UnitRepartitionPoint(buildDefended, iaManager.DefenseUnits.Count, spacingUnit);

        if (iaManager.DefenseUnits.Count <= unitPoint.Count)
        {
            unit.ReceiveOrder(new OrderData(EOrderType.MOVETO, unitPoint[unitPoint.Count - 1]));
        }
        else
        {
            unit.ReceiveOrder(new OrderData(EOrderType.MOVETO, buildDefended));
        }
        
    }
    #endregion METHODES
}

