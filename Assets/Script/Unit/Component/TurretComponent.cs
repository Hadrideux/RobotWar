using UnityEngine;

public class TurretComponent : MonoBehaviour
{
    #region ATTRIBUTS

    [SerializeField] private AUnitClass unit = null;

    [Space(5), Header("Turret Body")]    
    [SerializeField] protected Transform spawnShellPoint = null;
    [SerializeField] protected GameObject turretBody = null;

    [Space(5), Header("Ammo")]
    [SerializeField] protected ShellController shellController = null;
    [SerializeField] protected float reloading = 0f;

    #endregion ATTRIBUTS

    #region PROPERTIES
    public AUnitClass Unit
    {
        get => unit;
        set => unit = value;
    }
    public Transform SpawnShellPoint => spawnShellPoint;
    public ShellController ShellController => shellController;

    #endregion PROPERTIES

    #region METHODS
    #region MONO
    private void Update()
    {
        if (reloading > 0)
        {
            reloading -= Time.deltaTime;
        }
    }
    #endregion MONO
    public void AimAndFire(GameObject target)
    {
        TurnTurret(target);
    }
    private void TurnTurret(GameObject target)
    {
        Vector3 dirTarget = target.transform.position;

        Vector3 facingTarget = turretBody.transform.forward;
        Vector3 toTarget = (dirTarget - turretBody.transform.position).normalized;

        float angle = Vector3.Angle(facingTarget, toTarget);

        turretBody.transform.rotation = Quaternion.RotateTowards(turretBody.transform.rotation, Quaternion.LookRotation(toTarget), 90 * Time.deltaTime);

        if (angle <= 0.25 && reloading <= 0)
        {
            Fire(target);
        }
    }
    private void Fire(GameObject target)
    {
        ShellController shell = Instantiate(shellController, spawnShellPoint.position, Quaternion.identity);
        shell.SetDirection(target.transform.position);
        shell.ShellFaction = unit.FactionObject;

        reloading = ShellController.AmmoData.ReloadTime;
    }
    #endregion METHODS
}
