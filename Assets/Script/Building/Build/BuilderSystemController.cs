using UnityEngine;

public class BuilderSystemController : MonoBehaviour
{
    #region ATTRIBUTS

    [Header("Manager")]
    [SerializeField] private PlayerInteraction playerInteraction = null;
    [SerializeField] private BuilderSystemManager builderManager = null;

    [Header("Grid")]
    [SerializeField] private Grid buildGrid = null;
    [SerializeField] private PlaceableObjectComponent objectToPlace = null;

    [Space(5)]
    [Header("Mask interaction")]
    [SerializeField] private LayerMask placementmask = new LayerMask();
    #endregion ATTRIBUTS

    #region PROPERTIES
    public LayerMask PlacementMask => placementmask;
    public PlaceableObjectComponent ObjectToPlace => objectToPlace;
    #endregion PROPERTIES

    #region METHODES
    #region MONO
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInteraction = PlayerInteraction.Instance;
        builderManager = BuilderSystemManager.Instance;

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

    
    #endregion
    public void InitializeWithObject(ABuildClass prefab)
    {
        RaycastHit hit = playerInteraction.GetMouseWorlPosition(placementmask);

        if (hit.collider == null)
            return;

        ABuildClass obj = Instantiate(prefab, hit.point, Quaternion.identity);
        obj.ObjectFaction = EFactionType.ALLY;

        objectToPlace = obj.GetComponent<PlaceableObjectComponent>();
    }
    private bool CanBePlaced(PlaceableObjectComponent placeableObject)
    {

        return true;
    }

    public void PlaceBuilding()
    {
        
        if (objectToPlace == null)
        {
            return;
        }

        if (CanBePlaced(objectToPlace))
        {
            objectToPlace.Place();
            objectToPlace = null;
        }
        else
        {
            Destroy(objectToPlace.gameObject);
        }
    }

    public void CancelBuilding()
    {
        if(objectToPlace != null)
        {
            Destroy(objectToPlace.gameObject);
        }
    }
    #endregion


}
