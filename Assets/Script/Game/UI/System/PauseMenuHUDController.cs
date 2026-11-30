using UnityEngine;
using UnityEngine.UIElements;

public class PauseMenuHUDController : MonoBehaviour
{
    #region ATTRIBUTS
    [SerializeField] private UIDocument systemHUD = null;
    private VisualElement pauseMenuPanel = null;
    #endregion ATTRIBUTS

    #region METHODS
    #region MONO
    void Start()
    {
        GameManager.Instance.OnGameStateChange += GameStateAction;
        GameStateAction(GameManager.Instance.CurrentGameState);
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
        GameManager.Instance.OnGameStateChange -= GameStateAction;
    }
    private void OnApplicationQuit()
    {
        GameManager.Instance.OnGameStateChange -= GameStateAction;
    }
   
    #endregion MONO
    private void GameStateAction(EGameState state)
    {
        Debug.Log(state.ToString());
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
        GameManager.Instance.OnGameState(EGameState.PLAY);
    }

    private void OnQuitClicked()
    {
        Debug.Log("Quit");
        GameManager.Instance.OnGameState(EGameState.QUIT);
    }

    #endregion METHODS
}
