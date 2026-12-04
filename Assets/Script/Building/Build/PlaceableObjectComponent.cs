using UnityEngine;

public class PlaceableObjectComponent : MonoBehaviour
{
    #region ATTRIBUT
    [SerializeField] private bool isPlaced = false;
    [SerializeField] private BoxCollider boxCollider = null;

    [SerializeField] private BuilderSystemController builderSystemController = null;
    #endregion

    #region PROPERTIES
    public bool IsPlaced => isPlaced;

    public Bounds ColliderBounds => boxCollider.bounds;
    #endregion

    #region METHODS
    #region MONO

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        // Check that it is being run in Play Mode, so it doesn't try to draw this in Editor mode
        if (Application.isPlaying)
            // Draw a sphere where the OverlapBox is (positioned where your GameObject is as well as a size)
            Gizmos.DrawWireCube(boxCollider.bounds.center, boxCollider.bounds.size);
    }
    #endregion
    public void Place()
    {
        isPlaced = true;
    }
    #endregion
}
