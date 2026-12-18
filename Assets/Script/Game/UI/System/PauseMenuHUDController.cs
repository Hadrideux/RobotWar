using UnityEngine;
using UnityEngine.UIElements;

public class PauseMenuHUDController : MonoBehaviour
{
    #region ATTRIBUTS
    [Header("Manager")]
    [SerializeField] private GameManager gameManager = null;

    [Space(5)]
    [SerializeField] private UIDocument systemHUD = null;
    private VisualElement pauseMenuPanel = null;
    #endregion ATTRIBUTS

    #region METHODS
    #region MONO
    void Start()
    {
        gameManager = GameManager.Instance;
        gameManager.OnGameStateChange += GameStateAction;
        GameStateAction(gameManager.CurrentGameState);
    }
    void OnEnable()
    {

        pauseMenuPanel = systemHUD.rootVisualElement.Q("PauseMenuPanel");

        pauseMenuPanel.Q<Button>("ResumeGame").clicked += OnStartclicked;
        pauseMenuPanel.Q<Button>("QuitGame").clicked += OnQuitClicked;
    }
    void OnDisable()
    {

        pauseMenuPanel.Q<Button>("ResumeGame").clicked -= OnStartclicked;
        pauseMenuPanel.Q<Button>("QuitGame").clicked -= OnQuitClicked;
    }

    private void OnDestroy()
    {
        gameManager.OnGameStateChange -= GameStateAction;
    }
    private void OnApplicationQuit()
    {
        gameManager.OnGameStateChange -= GameStateAction;
    }

    #endregion MONO
    private void GameStateAction(EGameState state)
    {
        switch (state)
        {
            case EGameState.PLAY:
                HandlePauseMenuPanel(DisplayStyle.None);
                break;

            case EGameState.PAUSE:
                HandlePauseMenuPanel(DisplayStyle.Flex);
                break;

            default:
                HandlePauseMenuPanel(DisplayStyle.None);
                break;
        }
    }

    private void HandlePauseMenuPanel(DisplayStyle style)
    {
        pauseMenuPanel.style.display = style;
    }

    private void OnStartclicked()
    {
        Debug.Log("Start");
        gameManager.HandleGameState(EGameState.PLAY);
    }

    private void OnQuitClicked()
    {
        Debug.Log("Quit");
        gameManager.HandleGameState(EGameState.QUIT);
    }

    #endregion METHODS
}
