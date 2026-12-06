using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GridSelectionUI : MonoBehaviour
{
    private struct SlotEntry
    {
        public Sprite Icon;
        public string Label;
        public Action OnClick;

        public SlotEntry(Sprite icon, string label, Action onClick)
        {
            Icon = icon;
            Label = label;
            OnClick = onClick;
        }
    }

    #region ATTRBITUS
    [Header("Manager")]
    [SerializeField] private SelectableManager selectableManager = null;
    [SerializeField] private PlayerInteraction playerInteraction = null;
    [SerializeField] private BuilderSystemManager builderSystemManager = null;

    [Space(5)]
    [SerializeField] private BuildingUIController buildingUIController = null;
    [Space(5)]
    [SerializeField] private ABuildClass[] prefabArray = null;
    [Space(5)]
    [Header("HUD")]
    [SerializeField] private UIDocument HUDInterface = null;
    [SerializeField] private VisualTreeAsset buildSlot = null;
    private VisualElement gridCell = null;
    private VisualElement pageNav = null;
    private Label pageIndex = null;
    private Button previousButton = null;
    private Button nextButton = null;

    [Space(5)]
    [SerializeField] private int SlotsPerPage = 9;
    private List<SlotEntry> entries = new List<SlotEntry>();
    private int currentPage = 0;
    private int PageCount => Mathf.Max(1, Mathf.CeilToInt(entries.Count / (float)SlotsPerPage));
    #endregion ATTRBITUS

    #region METHODES
    #region MONO
    private void OnEnable()
    {
        gridCell = HUDInterface.rootVisualElement.Q("GridContainer");
        pageNav = HUDInterface.rootVisualElement.Q("PageNav");
        pageIndex = HUDInterface.rootVisualElement.Q<Label>("PageIndex");
        previousButton = HUDInterface.rootVisualElement.Q<Button>("PreviousPage");
        nextButton = HUDInterface.rootVisualElement.Q<Button>("NextPage");

        //previousButton.clicked += ShowPreviousPage;
        //nextButton.clicked += ShowNextPage;

        ShowBuildings();
    }
    private void Start()
    {
        selectableManager = SelectableManager.Instance;
        playerInteraction = PlayerInteraction.Instance;
        builderSystemManager = BuilderSystemManager.Instance;

        selectableManager.OnBuildingSelected += OnBuildingSelected;
        selectableManager.OnSelectionCleared += ShowBuildings;
        selectableManager.OnUnitSelected += ShowBuildings;

    }

    private void OnDisable()
    {
        //previousButton.clicked -= ShowPreviousPage;
        //nextButton.clicked -= ShowNextPage;
    }

    private void OnDestroy()
    {
        selectableManager.OnBuildingSelected -= OnBuildingSelected;
        selectableManager.OnSelectionCleared -= ShowBuildings;
        selectableManager.OnUnitSelected -= ShowBuildings;
    }
    private void OnApplicationQuit()
    {
        selectableManager.OnBuildingSelected -= OnBuildingSelected;
        selectableManager.OnSelectionCleared -= ShowBuildings;
        selectableManager.OnUnitSelected -= ShowBuildings;
    }
    #endregion MONO
    #endregion METHODES

    private void OnBuildingSelected(ABuildClass build)
    {
        if (build is Assembly factory)
            ShowUnits(factory);
        else
            ShowBuildings();
    }

    private void ShowBuildings()
    {
        entries.Clear();
        foreach (ABuildClass prefab in prefabArray)
            entries.Add(new SlotEntry(prefab.BuildData.BuildingIcon, prefab.BuildData.BuildName, () => BuildSelected(prefab)));
        ShowPage(0);
    }

    private void ShowUnits(Assembly factory)
    {
        entries.Clear();
        foreach (AUnitClass unit in factory.UnitProductibleList)
            entries.Add(new SlotEntry(unit.UnitData.UnitIcon, unit.UnitData.UnitName, () => buildingUIController.AssemblyProductionSelect(unit)));
        ShowPage(0);
    }

    private void ShowPage(int page)
    {
        currentPage = Mathf.Clamp(page, 0, PageCount - 1);
        gridCell.Clear();

        int start = currentPage * SlotsPerPage;
        for (int i = 0; i < SlotsPerPage; i++)
        {
            int index = start + i;
            if (index < entries.Count)
                AddSlot(entries[index]);
            else
                AddEmptySlot();
        }
        /*
                previousButton.SetEnabled(currentPage > 0);
                nextButton.SetEnabled(currentPage < PageCount - 1);
                pageIndex.text = $"{currentPage + 1}/{PageCount}";

                // Pas de navigation s'il n'y a qu'une page
                pageNav.style.display = PageCount > 1 ? DisplayStyle.Flex : DisplayStyle.None;
                */
    }
    private void ShowPreviousPage() => ShowPage(currentPage - 1);
    private void ShowNextPage() => ShowPage(currentPage + 1);

    private void AddSlot(SlotEntry entry)
    {
        VisualElement slot = buildSlot.Instantiate();
        slot.Q<Image>("PrefabIcon").sprite = entry.Icon;
        slot.Q<Label>("PrefabName").text = entry.Label;
        slot.Q<Button>("PrefabButton").clicked += entry.OnClick;
        gridCell.Add(slot);
    }
    private void AddEmptySlot()
    {
        VisualElement empty = new VisualElement();
        empty.AddToClassList("slot");
        empty.AddToClassList("slot--empty");
        gridCell.Add(empty);
    }

    private void BuildSelected(ABuildClass prefab)
    {
        playerInteraction.ChangePlayerState(EPlayerState.CONSTURCTION);
        builderSystemManager.SelectedBuild = prefab;
    }
}
