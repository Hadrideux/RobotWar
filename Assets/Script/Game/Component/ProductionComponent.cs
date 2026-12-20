using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class ProductionComponent : MonoBehaviour
{
    #region ATTRIBUTS
    [Header("UI Production")]
    [SerializeField] private Image productionBar = null;
    [SerializeField] private TMP_Text productionText = null;

    [Space(5), Header("Production Stat")]
    [SerializeField] private float productionTime = 1;
    #endregion ATTRIBUTS

    #region PROPERTIES

    #endregion PROPERTIES

    #region METHODS
    #region MONO
    #endregion MONO
    public void InitCompo(float time)
    {
        productionTime = time;

        if (productionText == null)
            return;

        productionText.text = productionTime.ToString();
    }
    public void ProductionUpdate(float time)
    {
        if (productionBar == null || productionText == null)
            return;

        float timeRemaining = Mathf.CeilToInt(productionTime - time);
        productionText.text = timeRemaining.ToString();
        productionBar.fillAmount = time / productionTime ;
    }
    #endregion METHODS

}
