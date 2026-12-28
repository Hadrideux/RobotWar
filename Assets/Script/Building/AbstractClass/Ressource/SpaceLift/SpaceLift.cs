using UnityEngine;

public class SpaceLift : ABuildClass
{
    #region ATTRIBUTS
    [Header("Component")]
    [SerializeField] private ProductionComponent productionComponent = null;

    [Space(5), Header("Ressource")]
    [SerializeField] private float productionTime = 0;
    [SerializeField] private int requisitionRate = 0;

    [Space(5), Header("Capture")]
    [SerializeField] private LayerMask layerMask = 0;
    [SerializeField] private float captureDistance = 0;
    [SerializeField] private float captureDuration = 0;
    [SerializeField] private float currentCaptureProgression = 0;
    [SerializeField] private float captureMultiplier = 0;

    [SerializeField] private SphereCollider colliderZone = null;
    #endregion ATTRIBUTS

    #region METHODE
    #region MONO
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        // Check that it is being run in Play Mode, so it doesn't try to draw this in Editor mode
        if (Application.isPlaying)
            // Draw a sphere where the OverlapBox is (positioned where your GameObject is as well as a size)
            Gizmos.DrawWireSphere(transform.position, colliderZone.radius);
    }

    protected override void Awake()
    {
        base.Awake();

        productionComponent.InitCompo(productionTime);
    }
    protected override void Start()
    {
        base.Start();

        colliderZone.radius = buildData.BuildZoneRadius;
    }
    // Update is called once per frame
    void Update()
    {
        if (gameManager.CurrentGameState != EGameState.PLAY)
            return;

        if(productionComponent.ProductionTimer())
        {
            ProduceRequisition();
        }
        //ScanForCapture();
        //CaptureTimer();
    }

    #endregion MONO
    #region ABSTRACT
    protected override void BuildDestroyed()
    {
        Destroy(gameObject);
    }

    #endregion ABSTRACT
    private void ProduceRequisition()
    {
        requisitionFaction.RequisitionStock += requisitionRate;
    }

    public void AddWarehouseBonus(int value)
    {
        requisitionRate += value;
    }

    public void RemoveWarehouseBonus(int value)
    {
        requisitionRate -= value;
    }

    public void ScanForCapture()
    {
        Collider[] targetCol = Physics.OverlapSphere(transform.position, captureDistance, layerMask);

        float playerUnit = 0;
        float IaUnit = 0;
        for (int i = 0; i < targetCol.Length; i++)
        {
            AUnitClass unitScanned = targetCol[i].gameObject.GetComponent<AUnitClass>();
            /*
            switch(unitScanned.FactionObject)
            {
                case EFactionType.ALLY:
                    playerUnit ++;
                    break;

                case EFactionType.IA:
                    IaUnit++;
                    break;

                default:
                    break;
            }
            */
        }

        if (IaUnit > playerUnit)
        {
            captureMultiplier = Mathf.Clamp(IaUnit / playerUnit, 0, Mathf.Infinity);
        }
        else if (IaUnit < playerUnit)
        {
            captureMultiplier = Mathf.Clamp(playerUnit / IaUnit, 0, Mathf.Infinity);
        }
        else
        {
            captureMultiplier = 1;
        }
    }

    private void CaptureTimer()
    {
        if (currentCaptureProgression > captureDuration)
        {
            /*
            switch (ObjectFaction)
            {
                case EFactionType.ALLY:
                    buildFaction = EFactionType.IA;
                    break;
                case EFactionType.IA:
                    buildFaction = EFactionType.ALLY;
                    break;
                default:
                    buildFaction = EFactionType.NEUTRAL;
                    break;
            }
            */
            requisitionFaction = RequisitionManager.Instance.GetRequisitionData(FactionObject);

            currentCaptureProgression = 0;
        }
        else
        {
            currentCaptureProgression += captureMultiplier * Time.deltaTime;
        }
    }


    #endregion METHODE
}
