using UnityEngine;

public class ObjectDragComponent : MonoBehaviour
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private PlayerInteraction playerInteraction = null;
    [SerializeField] private BuilderSystemManager builderManager = null;

    [SerializeField] private BuilderSystemController builderSystemController = null;
    #endregion ATTRIBUTS

    #region METHODS
    #region MONO
    void Start()
    {
        playerInteraction = PlayerInteraction.Instance;
        builderManager = BuilderSystemManager.Instance;
    }

    void Update()
    {
        if (builderSystemController.GhostObjecttToPlace == null)
            return;

        RaycastHit hit = playerInteraction.GetMouseWorlPosition(builderManager.PlacementMask);

        if (hit.collider == null)
            return;

        builderSystemController.GhostObjecttToPlace.transform.position = hit.point;
    }
    #endregion MONO
    #endregion METHODS

}
