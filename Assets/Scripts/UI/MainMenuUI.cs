
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using TMPro;
using UI_InputSystem.Base;
public enum GameState
{
    NotStarted,
    Playing,
    Paused,
    Completed
}
public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private TMP_Text finalTimeText;
    [Header("Panels")]
    [SerializeField] private GameObject startMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject completePanel;
    [SerializeField] private GameObject tutorialPanel;
    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button doneButton;
    [SerializeField] private Button tutorialStartButton;
    [SerializeField] private Button leaderboardButton;
    [SerializeField] private Button completeLeaderboardButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [Header("References")]
    [SerializeField] private GameManager gameManager; 
    [SerializeField] private LootLockerManager lootLockerManager;
    [SerializeField] private LeaderboardUIController leaderboardUIController;
    private static bool isRestarting;
    private void Awake()
    {
        startButton.onClick.AddListener(StartGame);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);
        backButton.onClick.AddListener(CloseSettings);
        doneButton.onClick.AddListener(CompleteGame);
        tutorialStartButton.onClick.AddListener(BeginQuest);
        leaderboardButton.onClick.AddListener(OpenLeaderboard);
        completeLeaderboardButton.onClick.AddListener(OpenLeaderboardFromComplete);
        resumeButton.onClick.AddListener(ResumeGame);
        restartButton.onClick.AddListener(RestartGame);
    }
    private void OnEnable()
    {
        GameEvents.OnQuestCompleted += ShowCompletePanel;
        GameEvents.OnBackToMainMenu += ShowStartMenu;
    }

    private void OnDisable()
    {
        GameEvents.OnQuestCompleted -= ShowCompletePanel;
        GameEvents.OnBackToMainMenu -= ShowStartMenu;
    }
    
    public void ShowStartMenu()
    {
        gameManager.PauseQuest();

        startMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        completePanel.SetActive(false);
        tutorialPanel.SetActive(false);

        Time.timeScale = 0f;

        UpdateMenuButtons();
    }

    private void Start()
    {
        settingsPanel.SetActive(false);
        tutorialPanel.SetActive(false);
        completePanel.SetActive(false);

        if (isRestarting)
        {
            isRestarting = false;

            startMenuPanel.SetActive(false);

            GameEvents.RaiseStartQuest();

            AudioManager.Instance.PlayMusic();
        }
        else
        {
            ShowStartMenu();
        }
    }
    private void UpdateMenuButtons()
    {
        bool hasStarted =
            gameManager.CurrentState != GameState.NotStarted;

        startButton.gameObject.SetActive(!hasStarted);
        resumeButton.gameObject.SetActive(hasStarted);
        restartButton.gameObject.SetActive(hasStarted);

        resumeButton.interactable =
            gameManager.CurrentState == GameState.Paused;
    }
    private void StartGame()
    {
        if (gameManager.CurrentState != GameState.NotStarted)
            return;

        startMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        tutorialPanel.SetActive(true);

        AudioManager.Instance.PlayMusic();
        AudioManager.Instance.PlaySFX(SoundType.PanelOpen);
    }
    private void ResumeGame()
    {
        if (gameManager.CurrentState != GameState.Paused)
            return;

        startMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        tutorialPanel.SetActive(false);

        gameManager.ResumeQuest();
    }
    private void BeginQuest()
    {
        tutorialPanel.SetActive(false);
        GameEvents.RaiseStartQuest();
      //  gameManager.StartQuest();
    }
    private void OpenLeaderboard()
    {
        GameEvents.RaiseOpenLeaderboard(startMenuPanel);
    }
    private void OpenLeaderboardFromComplete()
    {
        GameEvents.RaiseOpenLeaderboard(completePanel);
    }
    private void OpenSettings()
    {
        settingsPanel.SetActive(true);
        AudioManager.Instance.PlaySFX(SoundType.PanelOpen);
    }
    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        AudioManager.Instance.PlaySFX(SoundType.PanelOpen);
    }
    private void ShowCompletePanel()
    {
        float finalTime = gameManager.GetElapsedTime();
        int score = Mathf.RoundToInt(finalTime * 1000f);

        lootLockerManager!.SubmitScore(score);
        int minutes = Mathf.FloorToInt(finalTime / 60);
        int seconds = Mathf.FloorToInt(finalTime % 60);

        finalTimeText.text = $"Your Time: {minutes:00}:{seconds:00}";
        completePanel.SetActive(true);
    }
    private void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    private void RestartGame()
    {
        isRestarting = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
    private void CompleteGame()
    {
        ShowStartMenu();
    }
    private void OnDestroy()
    {
        startButton.onClick.RemoveListener(StartGame);
        settingsButton.onClick.RemoveListener(OpenSettings);
        quitButton.onClick.RemoveListener(QuitGame);
        backButton.onClick.RemoveListener(CloseSettings);
        doneButton.onClick.RemoveListener(CompleteGame);
        tutorialStartButton.onClick.RemoveListener(BeginQuest);
         leaderboardButton.onClick.RemoveListener(OpenLeaderboard);
         completeLeaderboardButton.onClick.RemoveListener(OpenLeaderboardFromComplete);
         resumeButton.onClick.RemoveListener(ResumeGame);
         restartButton.onClick.RemoveListener(RestartGame);
    }
}
