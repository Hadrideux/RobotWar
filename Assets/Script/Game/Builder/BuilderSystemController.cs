using UnityEngine;

public class BuilderSystemController : MonoBehaviour
{
    #region ATTRIBUTS

    [Header("Manager")]
    [SerializeField] private PlayerInteraction playerInteraction = null;
    [SerializeField] private BuilderSystemManager builderManager = null;
    [SerializeField] private RequisitionManager requisitionManager= null;

    [Header("Prafeb Build")]
    [SerializeField] private GameObject ghostObjecttToPlace = null;
    [SerializeField] private ABuildClass objectToPlace = null;

    #endregion ATTRIBUTS

    #region PROPERTIES
    public GameObject GhostObjecttToPlace => ghostObjecttToPlace;
    #endregion PROPERTIES

    #region METHODES
    #region MONO
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInteraction = PlayerInteraction.Instance;
        builderManager = BuilderSystemManager.Instance;
        requisitionManager = RequisitionManager.Instance;

        builderManager.OnBuildSelected += InitializeWithObject;
        playerInteraction.OnConfirmPlacement += PlaceBuilding;
        playerInteraction.OnCancelAction += CancelBuilding;
    }

    private void OnDestroy()
    {
        builderManager.OnBuildSelected -= InitializeWithObject;
        playerInteraction.OnConfirmPlacement -= PlaceBuilding;
        playerInteraction.OnCancelAction -= CancelBuilding;
    }
    private void OnApplicationQuit()
    {
        builderManager.OnBuildSelected -= InitializeWithObject;
        playerInteraction.OnConfirmPlacement -= PlaceBuilding;
        playerInteraction.OnCancelAction -= CancelBuilding;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        // Check that it is being run in Play Mode, so it doesn't try to draw this in Editor mode
        if (Application.isPlaying && objectToPlace != null)
        {
            // Draw a sphere where the OverlapBox is (positioned where your GameObject is as well as a size)
            BoxCollider prefabColldier = objectToPlace.PlaceableComponent.BoxCollider;
            Gizmos.DrawWireCube(ghostObjecttToPlace.transform.TransformPoint(prefabColldier.center), prefabColldier.size);
        }
    }
    #endregion
    public void InitializeWithObject(ABuildClass prefab)
    {
        if (prefab == null)
            return;

        if (ghostObjecttToPlace != null)
        {
            Destroy(ghostObjecttToPlace);
            ghostObjecttToPlace = null;
        }

        RaycastHit hit = playerInteraction.GetMouseWorlPosition(builderManager.PlacementMask);

        if (hit.collider == null) hit = new RaycastHit();

        ghostObjecttToPlace = Instantiate(prefab.BuildData.GhostPrefab, hit.point, Quaternion.identity);
        objectToPlace = prefab;
    }
    public void PlaceBuilding()
    {
        if (ghostObjecttToPlace == null) return;

        bool requiresTower = objectToPlace.BuildData.RequiresTowerZone;
        bool zoneOk = !requiresTower || builderManager.FindTowerInZone(ghostObjecttToPlace.transform.position, EFactionType.ALLY) != null;

        if (CanBePlaced(ghostObjecttToPlace) && zoneOk)
        {
            ABuildClass obj = Instantiate(objectToPlace, ghostObjecttToPlace.transform.position, ghostObjecttToPlace.transform.rotation);
            obj.ObjectFaction = EFactionType.ALLY;
            requisitionManager.GetRequisitionData(EFactionType.ALLY).RequisitionStock -= obj.BuildData.BuildingCost;

            objectToPlace = null;
            Destroy(ghostObjecttToPlace.gameObject);
            ghostObjecttToPlace = null;

            playerInteraction.ChangePlayerState(EPlayerState.COMMAND);
        }
    }
    private bool CanBePlaced(GameObject placeableObject)
    {
        Transform pos = placeableObject.transform;
        BoxCollider prefabColldier = objectToPlace.PlaceableComponent.BoxCollider;
        
        Vector3 halfExtents = prefabColldier.size / 2 - Vector3.one * 0.05f;
        Vector3 center = pos.TransformPoint(prefabColldier.center);
        LayerMask obstacle = builderManager.ObstacelMask;

        bool placeFree = !Physics.CheckBox(center, halfExtents, pos.rotation, obstacle, QueryTriggerInteraction.Ignore);        
        bool enoughRequisition = requisitionManager.GetRequisitionData(EFactionType.ALLY).RequisitionStock >= objectToPlace.BuildData.BuildingCost;
        
        return placeFree && enoughRequisition;
    }
    public void CancelBuilding()
    {
        if (objectToPlace != null)
        {
            objectToPlace = null;

            Destroy(ghostObjecttToPlace);
            ghostObjecttToPlace = null;
        }
    }
    #endregion


}
