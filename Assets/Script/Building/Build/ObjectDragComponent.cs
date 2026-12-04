using UnityEngine;

public class ObjectDragComponent : MonoBehaviour
{
    #region ATTRIBUTS
    [SerializeField] private PlayerInteraction playerInteraction = null;

    [SerializeField] private BuilderSystemController builderSystemController = null;
    #endregion ATTRIBUTS

    #region METHODS
    #region MONO
    void Start()
    {
        playerInteraction = PlayerInteraction.Instance;
    }

    void Update()
    {
        if (builderSystemController.GhostObjecttToPlace == null)
            return;

        RaycastHit hit = playerInteraction.GetMouseWorlPosition(builderSystemController.PlacementMask);

        if (hit.collider == null)
            return;

        builderSystemController.GhostObjecttToPlace.transform.position = hit.point;
    }
    #endregion MONO
    #endregion METHODS

}
