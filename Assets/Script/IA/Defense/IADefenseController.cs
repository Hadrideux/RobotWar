using UnityEngine;

public class IADefenseController : MonoBehaviour
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private IAManager iaManager = null;
    [SerializeField] private OrderData order = null;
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

    // Update is called once per frame
    void Update()
    {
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
        order = new OrderData(EOrderType.MOVETO, buildAttacked.transform.position);

        foreach (AUnitClass unit in iaManager.DefenseUnits)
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

