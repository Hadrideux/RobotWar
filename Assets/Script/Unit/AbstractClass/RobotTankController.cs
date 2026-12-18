public class RobotTankController : AUnitClass
{
    #region ATTRIBUTS
    #endregion

    #region METHODE
    #region MONO
    #endregion
    #region ABSTRACT

    public override void TakeDamage(AmmoData hitData)
    {
        switch (hitData.AmmoType)
        {
            case (EAmmoType.PHYSIQUE):
                healthComponent.CurrentHealth -= hitData.Damage;

                if (healthComponent.CurrentHealth <= 0)
                {
                    UnitKilled();
                }
                break;

            default:
                break;
        }
    }


    #endregion  ABSTRACT

    #endregion


}
