using UnityEngine;
using UnityEngine.UIElements;

public class GameResultHUDController : MonoBehaviour
{
    #region ATTRIBUTS
    [SerializeField] private UIDocument systemHUD = null;
    private VisualElement gameResultPanel = null;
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

        gameResultPanel = systemHUD.rootVisualElement.Q("GameResultPanel");

        gameResultPanel.Q<Button>("RestartGame").clicked += OnRestartclicked;
        gameResultPanel.Q<Button>("QuitGame").clicked += OnQuitClicked;
    }
    void OnDisable()
    {

        gameResultPanel.Q<Button>("RestartGame").clicked -= OnRestartclicked;
        gameResultPanel.Q<Button>("QuitGame").clicked -= OnQuitClicked;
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
        switch (state)
        {
            case EGameState.VICTORY:
                HandlegameResultPanel(DisplayStyle.Flex);

                break;
            case EGameState.DEFEAT:
                HandlegameResultPanel(DisplayStyle.Flex);
                break;

            default:
                HandlegameResultPanel(DisplayStyle.None);
                break;
        }
    }
    private void HandlegameResultPanel(DisplayStyle style)
    {
        gameResultPanel.style.display = style;

        if (gameResultPanel.style.display != DisplayStyle.None)
        {
            gameResultPanel.Q<Label>("GameResult").text = GameManager.Instance.CurrentGameState.ToString();
        }
    }

    private void OnRestartclicked()
    {
        Debug.Log("Start");
        GameManager.Instance.OnGameState(EGameState.PLAY);
    }

    private void OnQuitClicked()
    {
        Debug.Log("Quit");
        GameManager.Instance.OnGameState(EGameState.QUIT);
    }
    #endregion METHDOS



}