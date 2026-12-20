using System;
using Unity.VisualScripting;
using UnityEngine;

public class HeadQuarter : ABuildClass
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private ObjectiveManager objectiveManager = null;
    [SerializeField] private IAManager iaManager = null;
    #endregion ATTRIBUTS

    #region PROPERTY

    #endregion PROPERTY

    #region EVENT


    #endregion  EVENT

    #region METHODES
    #region MONO
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();

        objectiveManager = ObjectiveManager.Instance;
        iaManager = IAManager.Instance;

        if (FactionObject != EFactionType.IA)
        {
            iaManager.PlayerHQ = this;
        }
    }
    #endregion MONO
    #region ASBTRACT
    protected override void BuildDestroyed()
    {
        Debug.Log("Destroyed : " + this.name);
        objectiveManager.HQDestroyed(buildFaction);

        Destroy(gameObject);

    }
    #endregion ABSTRACT

    #endregion METHODES
}
