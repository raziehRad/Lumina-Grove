using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Gameplay Controllers")]
    [SerializeField] private Behaviour[] gameplayControllers;

    [Header("Gameplay UI")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private GameObject mobileControls;
    [SerializeField] private GameObject interactPanel;

    public GameState CurrentState { get; private set; }
        = GameState.NotStarted;

    private float elapsedTime;
    private int lastReportedSecond;

    private void Awake()
    {
        SetGameplayEnabled(false);
        SetGameplayUI(false);
    }

    private void OnEnable()
    {
        GameEvents.OnStartQuest += StartQuest;
        GameEvents.OnCompleteQuest += CompleteQuest;
        GameEvents.OnBackToMainMenu += HandleBackToMainMenu;
        GameEvents.OnOpenPauseMenu += HandleOpenPauseMenu;
    }

    private void OnDisable()
    {
        GameEvents.OnStartQuest -= StartQuest;
        GameEvents.OnCompleteQuest -= CompleteQuest;
        GameEvents.OnBackToMainMenu -= HandleBackToMainMenu;
        GameEvents.OnOpenPauseMenu -= HandleOpenPauseMenu;
    }

    private void Update()
    {
        if (CurrentState != GameState.Playing)
            return;

        elapsedTime += Time.deltaTime;

        int currentSecond = Mathf.FloorToInt(elapsedTime);

        if (currentSecond != lastReportedSecond)
        {
            lastReportedSecond = currentSecond;
            GameEvents.RaiseTimerUpdated(currentSecond);
        }
    }

    public void StartQuest()
    {
        if (CurrentState != GameState.NotStarted)
            return;

        elapsedTime = 0f;
        lastReportedSecond = 0;

        CurrentState = GameState.Playing;

        Time.timeScale = 1f;

        SetGameplayEnabled(true);
        SetGameplayUI(true);

        GameEvents.RaiseTimerUpdated(0);
        GameEvents.RaiseQuestStarted();
    }

    public void PauseQuest()
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = GameState.Paused;

        Time.timeScale = 0f;

        SetGameplayEnabled(false);
        SetGameplayUI(false);
    }

    public void ResumeQuest()
    {
        if (CurrentState != GameState.Paused)
            return;

        CurrentState = GameState.Playing;

        Time.timeScale = 1f;

        SetGameplayEnabled(true);
        SetGameplayUI(true);
    }

    public void CompleteQuest()
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = GameState.Completed;

        SetGameplayEnabled(false);
        SetGameplayUI(false);

        GameEvents.RaiseQuestCompleted();
    }

    private void HandleBackToMainMenu()
    {
        PauseQuest();
    }

    private void HandleOpenPauseMenu(bool value)
    {
        if (value)
            ResumeQuest();
        else
            PauseQuest();
    }

    private void SetGameplayEnabled(bool value)
    {
        foreach (Behaviour controller in gameplayControllers)
        {
            if (controller != null)
                controller.enabled = value;
        }
    }

    private void SetGameplayUI(bool value)
    {
        questPanel.SetActive(value);
        mobileControls.SetActive(value);
        interactPanel.SetActive(false);
    }

    public float GetElapsedTime()
    {
        return elapsedTime;
    }
}