using UnityEngine;
using UnityEngine.UIElements;

public abstract class ABuildingUIClass : MonoBehaviour
{
    #region ATTRIBUTS
    protected VisualElement buildUIControl = null;

    [Header("Manager")]
    [SerializeField] protected SelectableManager selectableManager = null;

    [Space(5)]
    [Header("HUD")]
    [SerializeField] protected UIDocument HUDInterface = null;
    [SerializeField] protected string panelName = "";

    #endregion ATTRIBUTS

    #region METHODS
    #region MONO
    protected void Awake()
    {
        buildUIControl = HUDInterface.rootVisualElement.Q(panelName);

        CloseBuildingUI();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        selectableManager = SelectableManager.Instance;

        buildUIControl.Q<Button>("CloseButton").clicked += selectableManager.DeselectAll;

        selectableManager.OnBuildingSelected += OpenBuildingUI;
        selectableManager.OnSelectionCleared += CloseBuildingUI;
        selectableManager.OnUnitSelected += CloseBuildingUI;
    }

    void OnDestroy()
    {
        buildUIControl.Q<Button>("CloseButton").clicked -= selectableManager.DeselectAll;

        selectableManager.OnBuildingSelected -= OpenBuildingUI;
        selectableManager.OnSelectionCleared -= CloseBuildingUI;
        selectableManager.OnUnitSelected -= CloseBuildingUI;
    }
    void OnApplicationQuit()
    {
        buildUIControl.Q<Button>("CloseButton").clicked -= selectableManager.DeselectAll;

        selectableManager.OnBuildingSelected -= OpenBuildingUI;
        selectableManager.OnSelectionCleared -= CloseBuildingUI;
        selectableManager.OnUnitSelected -= CloseBuildingUI;
    }
    #endregion MONO
    #endregion METHODS
    private void OpenBuildingUI(ABuildClass build)
    {
        if (IsMyBuilding(build))
        {
            buildUIControl.style.display = DisplayStyle.Flex;
            buildUIControl.Q<Label>("BuildName").text = build.BuildData.BuildName;

            DisplayBuildingUI(build);
        }
        else
        {
            CloseBuildingUI();
        }
    }

    abstract protected bool IsMyBuilding(ABuildClass build);
    abstract protected void DisplayBuildingUI(ABuildClass build);
    protected void CloseBuildingUI()
    {
        buildUIControl.style.display = DisplayStyle.None;
    }
}
