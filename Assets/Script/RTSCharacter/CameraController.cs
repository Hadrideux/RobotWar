using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    #region ATTRIBUTS
    private InputAction moveCamera = null;
    private InputAction zoomCamera = null;
    private InputAction lookAt = null;

    [Header("GameManager")]
    [SerializeField] private GameManager gameManager = null;

    [Space(5)]
    [Header("Camera Stat")]
    [SerializeField] private float speedMovement = 100f;
    [SerializeField] private float speedRotation = 100f;
    [SerializeField] private float zoomSpeed = 10f;

    [SerializeField] private float maxHeight = 15f;
    [SerializeField] private float minHeight = 5f;

    #endregion ATTRIBUTS

    #region METHODS
    #region MONO
    void Awake()
    {
        gameManager = GameManager.Instance;
    }
    void Start()
    {

        moveCamera = gameManager.CameraActionMap.FindAction("Move");
        zoomCamera = gameManager.CameraActionMap.FindAction("Zoom");
        lookAt = gameManager.CameraActionMap.FindAction("Look");
    }
    // Update is called once per frame
    void Update()
    {
        if (gameManager.CurrentGameState == EGameState.PLAY)
        {
            CameraMovement(moveCamera.ReadValue<Vector2>());
            LookAt(lookAt.ReadValue<float>());
            ZoomCamera(zoomCamera.ReadValue<float>());
        }
    }
    #endregion MONO
    private void CameraMovement(Vector2 move)
    {
        transform.Translate(new Vector3(move.x, 0, move.y) * speedMovement * Time.deltaTime);
    }

    private void LookAt(float look)
    {
        transform.Rotate(0, look * speedRotation * Time.deltaTime, 0);
    }

    private void ZoomCamera(float zoom)
    {
        Vector3 movementCamera = transform.position;

        movementCamera.y += zoom * zoomSpeed;

        Vector3 yAxisCamera = movementCamera;
        yAxisCamera.y = Mathf.Clamp(yAxisCamera.y, minHeight, maxHeight);
        transform.position = yAxisCamera;
    }
    #endregion METHODS



}
