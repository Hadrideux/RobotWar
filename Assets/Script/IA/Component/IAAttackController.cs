using UnityEngine;

public class IAAttackController : MonoBehaviour
{

    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private IAManager iaMAnager = null;
    [SerializeField] private OrderData order = null;
    #endregion  ATTRIBUTS

    #region METHODES
    #region MONO
    void Start()
    {
        iaMAnager = IAManager.Instance;

        iaMAnager.OnAttack += LaunchAttack;
        iaMAnager.OnUnitJoinAttack += TransmitOrder;
    }

    void OnDestroy()
    {
        iaMAnager.OnAttack -= LaunchAttack;
        iaMAnager.OnUnitJoinAttack -= TransmitOrder;
    }
    private void OnApplicationQuit()
    {
        iaMAnager.OnAttack -= LaunchAttack;
        iaMAnager.OnUnitJoinAttack -= TransmitOrder;
    }
    #endregion MONO
    public void LaunchAttack()
    {
        order = new OrderData(EOrderType.ATTACK, iaMAnager.PlayerHQ);
        foreach (AUnitClass unit in iaMAnager.AttackUnits)
        {
            TransmitOrder(unit);
        }
    }

    public void TransmitOrder(AUnitClass unit)
    {
        unit.ReceiveOrder(order);
    }
    #endregion METHODES
}
