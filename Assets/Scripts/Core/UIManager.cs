using UnityEngine;

/// <summary>
/// 各UIパネルの表示・非表示を集中管理するクラス
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject topPanel;
    [SerializeField] private GameObject modeSelectPanel;
    [SerializeField] private GameObject morsePlayPanel;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Mobile Support")]
    [SerializeField] private GameObject mobileInputButton;

    // AwakeはStartよりも先に呼ばれるため、初期化の競合を防ぐためにここで実行
    void Awake()
    {
        InitializeUI();
    }

    /// <summary>
    /// すべてのパネルを非表示にする（初期化用）
    /// </summary>
    public void InitializeUI()
    {
        if (topPanel != null) topPanel.SetActive(false);
        if (modeSelectPanel != null) modeSelectPanel.SetActive(false);
        if (morsePlayPanel != null) morsePlayPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    /// <summary>
    /// 指定されたゲーム状態に応じて表示パネルを切り替える
    /// </summary>
    public void ShowPanel(GameState state)
    {
        InitializeUI(); 

        switch (state)
        {
            case GameState.Top:
                if (topPanel != null) topPanel.SetActive(true);
                break;
            case GameState.ModeSelect:
                if (modeSelectPanel != null) modeSelectPanel.SetActive(true);
                break;
            case GameState.MorsePlay:
                if (morsePlayPanel != null) morsePlayPanel.SetActive(true);
                CheckDevice();
                break;
            case GameState.Result:
                if (resultPanel != null) resultPanel.SetActive(true);
                break;
            case GameState.Settings:
                if (settingsPanel != null) settingsPanel.SetActive(true);
                break;
        }
    }

    private void CheckDevice()
    {
        if (mobileInputButton != null)
        {
            bool isMobile = Application.isMobilePlatform;
            mobileInputButton.SetActive(isMobile);
        }
    }
}