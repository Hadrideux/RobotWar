using UnityEngine;

public class PlaceableObjectComponent : MonoBehaviour
{
    #region ATTRIBUT
    [SerializeField] private BoxCollider boxCollider = null;
    #endregion

    #region PROPERTIES
    public BoxCollider BoxCollider => boxCollider;
    #endregion
}
