using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EffectComponent : MonoBehaviour
{
    #region ATTRIBUTS
    [SerializeField] private AUnitClass unit = null;

    [Header("Effect Icon")]
    [SerializeField] private NetworkEffectData currentEffect = null;
    [SerializeField] private Image imageEffect = null;

    [SerializeField] private Coroutine coroutineEffect = null;
    #endregion

    #region PROPERTIES
    #endregion

    #region METHODE
    #region MONO
    void Awake()
    {
        HideEffect();
    }
    #endregion MONO
    public void ApplyIAEffect(NetworkEffectData effect)
    {
        if (coroutineEffect == null)
        {
            coroutineEffect = StartCoroutine(ApplyTemporaryEffect(effect));
            currentEffect = effect;
        }

    }

    private IEnumerator ApplyTemporaryEffect(NetworkEffectData effect)
    {
        //Applique le multiplicateur sur la stat concernée
        ModifyStat(effect.StatAffected, effect.StatModifier);

        //Affichage de l'UI de l'effet en cours sur l'unité
        ShowEffect(effect);        

        if (effect.EffectDuration > 0)
        {
            yield return new WaitForSeconds(effect.EffectDuration);
            ModifyStat(effect.StatAffected, 1);  //Annule l'effet

            HideEffect();
        }
    }

    public bool IsEligibleFor(EStatEffectedType effectType)
    {
        if (coroutineEffect != null)
            return false;

        switch (effectType)
        {
            case EStatEffectedType.SPEED:
                return unit.UnitData.UnitType != EUnitType.AIRCRAFT;
            default:
                return true;
        }
    }

    public void ModifyStat(EStatEffectedType type, float modifier)
    {
        switch (type)
        {
            case EStatEffectedType.SPEED:
                unit.NavMeshAgent.speed = unit.UnitData.MaxSpeed * modifier;
                break;

            default:
                break;
        }
    }

    public void ShowEffect(NetworkEffectData effect)
    {
        imageEffect.sprite = effect.ImageEffect;
        imageEffect.enabled = true;
    }

    public void HideEffect()
    {
        imageEffect.sprite = null;
        imageEffect.enabled = false;

        coroutineEffect = null;
        currentEffect = null;
    }
    #endregion METHODE


}
