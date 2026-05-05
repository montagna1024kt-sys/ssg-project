using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 【UI全体管理クラス】
/// パネル遷移と、設定画面開閉時のポーズ処理を仲介する
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private MorseQuestionManager questionManager;

    [Header("UI Panels")]
    [SerializeField] private GameObject topPanel;
    [SerializeField] private GameObject modeSelectPanel;
    [SerializeField] private GameObject morsePlayPanel;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject explainPanel;

    [SerializeField] private GameObject creditPanel;
    private GameState currentState;
    private GameState previousState;

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
        InitializeUI();
    }

    public void ShowPanel(GameState state)
    {
        // --- 設定画面を開く際のポーズ処理 ---
        if (state == GameState.Settings)
        {
            previousState = currentState;
            if (questionManager != null) questionManager.PauseTimer();
        }

        // ゲーム開始時の初期化
        if (state == GameState.MorsePlay && (currentState == GameState.Top || currentState == GameState.ModeSelect))
        {
            if (questionManager != null) questionManager.SetupSession();
        }

        currentState = state;
        InitializeUI(); 

        switch (state)
        {
            case GameState.Top: topPanel.SetActive(true); break;
            case GameState.ModeSelect: modeSelectPanel.SetActive(true); break;
            case GameState.MorsePlay: morsePlayPanel.SetActive(true); break;
            case GameState.Result: resultPanel.SetActive(true); break;
            case GameState.Settings: settingsPanel.SetActive(true); break;
            case GameState.Explain:  explainPanel.SetActive(true); break;
            case GameState.Credit:  creditPanel.SetActive(true); break;
        }
    }

    public void CloseSettings()
    {
        // --- 設定画面を閉じる際の再開処理 ---
        if (previousState == GameState.MorsePlay)
        {
            if (questionManager != null) questionManager.ResumeTimer();
        }
        ShowPanel(previousState);
    }

    public void InitializeUI()
    {
        topPanel.SetActive(false);
        modeSelectPanel.SetActive(false);
        morsePlayPanel.SetActive(false);
        resultPanel.SetActive(false);
        settingsPanel.SetActive(false);
        explainPanel.SetActive(false);
        creditPanel.SetActive(false);
    }
}