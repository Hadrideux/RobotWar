using UnityEngine;

public class ShellController : MonoBehaviour
{
    [SerializeField] private AmmoData ammoData = null;
    [SerializeField] private int shellLifeTime = 0;

    [SerializeField] private Rigidbody rb = null;
    [SerializeField] private Vector3 shellDir = Vector3.zero;

    [SerializeField] private EFactionType shellFaction = EFactionType.NONE;

    #region PROPERTIES
    public AmmoData AmmoData
    {
        get => ammoData;
        set => ammoData = value;
    }
    public EFactionType ShellFaction
    {
        get => shellFaction;
        set => shellFaction = value;
    }
    #endregion PROPERTIES

    #region METHODS
    #region MONO
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, shellLifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        Moving();
    }

    void OnTriggerEnter(Collider other)
    {
        ITargetableObject target = other.GetComponentInParent<ITargetableObject>();
        IDamageable damageable = other.GetComponentInParent<IDamageable>();

        if (target != null)
        {
            if (target.FactionObject == shellFaction)
                return;

            damageable.TakeDamage(ammoData);
            Destroy(gameObject);
        }
    }

    #endregion MONO
    
    private void Moving()
    {
        rb.linearVelocity = shellDir * ammoData.Speed;
    }

    public void SetDirection(Vector3 direction)
    {
        shellDir = (direction - transform.position).normalized;
        transform.LookAt(direction);
    }

    #endregion METHODS
}