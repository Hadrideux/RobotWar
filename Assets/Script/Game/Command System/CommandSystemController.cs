using System;
using System.Collections.Generic;
using UnityEngine;

public class CommandSystemController : MonoBehaviour
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private PlayerInteraction playerInteraction = null;
    [SerializeField] private SelectableManager selectionManager = null;

    [Space(5), Header("Marquer")]
    [SerializeField] private GameObject groundMarker = null;
    [SerializeField] private float spacingUnit = 0;
    #endregion ATTRIBUTS

    #region METHODE
    #region MONO
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInteraction = PlayerInteraction.Instance;
        selectionManager = SelectableManager.Instance;

        playerInteraction.OnExecuteOrder += ExecuteOrder;
    }

    private void OnDestroy()
    {
        playerInteraction.OnExecuteOrder -= ExecuteOrder;
    }
    private void OnApplicationQuit()
    {
        playerInteraction.OnExecuteOrder -= ExecuteOrder;
    }
    #endregion

    private void ExecuteOrder(RaycastHit hit)
    {
        if (selectionManager.SelectableObj.Count <= 0)
            return;

        OrderData orderData = null;
        Vector3 markerPos = Vector3.zero;

        if (hit.collider == null)
        {
            orderData = new OrderData(EOrderType.STOP);
        }
        else if (hit.collider.TryGetComponent(out ITargetableObject target))
        {
            if (!target.IsTargetable || target.FactionObject == EFactionType.ALLY)
                return;

            orderData = new OrderData(EOrderType.ATTACK, target);
            markerPos = target.TargetObject.transform.position;
        }
        else 
        {
            if(PushMoveOrder(hit.point))
            {
                groundMarker.transform.position = hit.point;
            }
            
            return;
        }

        if (PushOrder(orderData) && orderData.OrderType != EOrderType.STOP)
        {
            groundMarker.transform.position = markerPos;
        }
    }

    private bool PushOrder(OrderData orderData)
    {
        bool received = false;

        foreach (ISelectable selectable in selectionManager.SelectableObj)
        {
            IOrderReceiver unit = selectable as IOrderReceiver;
            if (unit != null)
            {
                unit.ReceiveOrder(orderData);
                received = true;
            }
        }
        return received;
    }

    private bool PushMoveOrder(Vector3 destination)
    {
        List<IOrderReceiver> receiver = new List<IOrderReceiver>();

        foreach (ISelectable obj in selectionManager.SelectableObj)
        {
            IOrderReceiver listener = obj as IOrderReceiver;

            if (listener != null)
            {
                receiver.Add(listener);
            }            
        }

        List<Vector3> unitPoint = Library.UnitRepartitionPoint(destination, receiver.Count, spacingUnit);

        for (int i = 0; i < receiver.Count; i++)
        {
            if (i < unitPoint.Count)
            {
                receiver[i].ReceiveOrder(new OrderData(EOrderType.MOVETO, unitPoint[i]));
            }
            else
            {
                receiver[i].ReceiveOrder(new OrderData(EOrderType.MOVETO, destination));
            }
        }

        return receiver.Count > 0;
    }
    #endregion


}
