using UnityEngine;
using UnityEngine.Serialization;

public class ModuleIA : ABuildClass
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private NetworkManager networkManager = null;

    [Space(5)]
    [Header("augmentLoad")]
    [SerializeField] private int bonusMaxLoad = 0;
    #endregion ATTRIBUTS

    #region METHODES
    #region MONO

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();

        networkManager = NetworkManager.Instance;

        AddLoadBonus();
    }

    #endregion MONO
    #region ABSTRACT
    protected override void BuildDestroyed()
    {
        NetworkManager.Instance.GetNetworkData(FactionObject).MaxLoad -= bonusMaxLoad;

        Destroy(gameObject);
    }
    #endregion ABSTRACT

    public void AddLoadBonus()
    {
        networkManager.GetNetworkData(FactionObject).MaxLoad += bonusMaxLoad;
    }
    #endregion METHODES
}
