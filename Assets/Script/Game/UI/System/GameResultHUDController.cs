using UnityEngine;
using UnityEngine.UIElements;

public class GameResultHUDController : MonoBehaviour
{
    #region ATTRIBUTS
    [SerializeField] private UIDocument systemHUD = null;

    [SerializeField] private GameManager gameManager = null;
    private VisualElement gameResultPanel = null;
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
            gameResultPanel.Q<Label>("GameResult").text = gameManager.CurrentGameState.ToString();
        }
    }

    private void OnRestartclicked()
    {
        Debug.Log("Start");
        gameManager.HandleGameState(EGameState.PLAY);
    }

    private void OnQuitClicked()
    {
        Debug.Log("Quit");
        gameManager.HandleGameState(EGameState.QUIT);
    }
    #endregion METHDOS



}