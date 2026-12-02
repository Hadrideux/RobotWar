using System.Collections.Generic;
using UnityEngine;

public class HeadQuarter : ABuildClass
{
    #region ATTRIBUTS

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

        if(FactionObject != EFactionType.IA)
        {
            IAManager.Instance.PlayerHQ = this;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnDestroy()
    {
        
    }
    #endregion MONO
    #region ASBTRACT
    protected override void BuildDestroyed()
    {
        Debug.Log("Destroyed : " + this.name);
        ObjectiveManager.Instance.HQDestroyed(buildFaction);

        Destroy(gameObject);

    }
    #endregion ABSTRACT

    #endregion METHODES
}
