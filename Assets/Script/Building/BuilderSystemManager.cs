using System;
using UnityEngine;

public class BuilderSystemManager : Singleton<BuilderSystemManager>
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private PlayerInteraction playerInteraction = null;

    [Space(5)]
    [Header("Production")]
    [SerializeField] private ABuildClass selectedBuild = null;

    #endregion ATTRIBUTS

    #region PROPERTIES
    public ABuildClass SelectedBuild
    {
        get => selectedBuild;
        set
        {
            selectedBuild = value;

            if (onBuildSelected != null)
            {
                onBuildSelected(value);
            }
        }
    }
    #endregion PROPERTIES

    #region EVENT

    private event Action<ABuildClass> onBuildSelected = null;
    public event Action<ABuildClass> OnBuildSelected
    {
        add
        {
            onBuildSelected -= value;
            onBuildSelected += value;
        }

        remove
        {
            onBuildSelected -= value;
        }
    }

    #endregion EVENT

    #region METHODES

    #region MONO
    protected override void Start()
    {
        base.Start();

        playerInteraction = PlayerInteraction.Instance;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
    #endregion MONO
    #endregion METHODES
}