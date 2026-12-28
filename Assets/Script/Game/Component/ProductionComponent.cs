using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class ProductionComponent : MonoBehaviour
{
    #region ATTRIBUTS
    [Header("UI Production")]
    [SerializeField] private Image productionBar = null;
    [SerializeField] private TMP_Text productionText = null;

    [Space(5), Header("Production Status")]
    [SerializeField] protected bool isProductionStart = false;
    [SerializeField] private float productionDuration = 1;
    [SerializeField] private float currentProductionTime = 0;
    #endregion ATTRIBUTS

    #region PROPERTIES
    public float ProductionDuration
    {
        get => productionDuration;
        set => productionDuration = value;
    }

    public bool IsProductionStart
    {
        get => isProductionStart;
        set => isProductionStart = value;
    }
    #endregion PROPERTIES

    #region METHODS
    #region MONO
    #endregion MONO
    public void InitCompo(float time)
    {
        productionDuration = time;

        if (productionText == null)
            return;

        productionText.text = productionDuration.ToString();
    }
    public void ProductionUIUpdate(float time)
    {
        if (productionBar == null || productionText == null)
            return;

        float timeRemaining = Mathf.CeilToInt(productionDuration - time);
        productionText.text = timeRemaining.ToString();
        productionBar.fillAmount = time / productionDuration;
    }

    public bool ProductionTimer()
    {
        if (currentProductionTime >= productionDuration)
        { 
            currentProductionTime = 0;
            ProductionUIUpdate(currentProductionTime);

            return true;
        }
        else
        {
            currentProductionTime += Time.deltaTime;
            ProductionUIUpdate(currentProductionTime);
        }

        return false;
    }
    #endregion METHODS

}
