using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class HealthComponnent : MonoBehaviour
{
    #region ATTRIBUTS
    [Header("UI Health")]
    [SerializeField] private Image healthBar = null;
    [SerializeField] private TMP_Text healthText = null;

    [Space(5), Header("Health Stat")]
    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float currentHealth = 0;

    [Space(5), Header("Armor Stat")]
    [SerializeField] private int maxArmor = 100;
    [SerializeField] private int currentArmor = 0;

    #endregion ATTRIBUTS

    #region PROPERTIES
    public float CurrentHealth
    {
        get => currentHealth;
        set
        {
            currentHealth = Mathf.Clamp(value, 0, maxHealth);            
            HealthUpdate();
        }
    }
    #endregion PROPERTIES

    #region METHODS
    #region MONO
    #endregion MONO

    public void InitCompo(float health, int armor)
    {
        maxHealth = health;
        CurrentHealth = maxHealth;
        
        maxArmor = armor;
        currentArmor = maxArmor;
    }

    private void HealthUpdate()
    {
        if (healthBar == null || healthText == null)
            return;

        healthText.text = currentHealth.ToString("0");
        healthBar.fillAmount = currentHealth / maxHealth;
    }
    #endregion METHODS
}
