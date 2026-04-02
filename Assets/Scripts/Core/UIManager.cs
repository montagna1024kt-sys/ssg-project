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
    [SerializeField] private GameObject settingsPanel; // 追加：設定画面用のパネル

    [Header("Mobile Support")]
    [SerializeField] private GameObject mobileInputButton;

    private GameObject currentPanel;

    void Start()
    {
        // 起動時は一度すべてリセット
        InitializeUI();
    }

    /// <summary>
    /// すべてのパネルを非表示にする（初期化用）
    /// </summary>
    private void InitializeUI()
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
    /// <param name="state">切り替え先のGameState</param>
    public void ShowPanel(GameState state)
    {
        InitializeUI(); // まず全部消す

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
                CheckDevice(); // プレイ画面に入るときにスマホ判定
                break;
            case GameState.Result:
                if (resultPanel != null) resultPanel.SetActive(true);
                break;
            case GameState.Settings: // 追加：設定画面の表示
                if (settingsPanel != null) settingsPanel.SetActive(true);
                break;
        }
    }

    /// <summary>
    /// 実行デバイスを確認し、スマホであれば専用入力を有効化する
    /// </summary>
    private void CheckDevice()
    {
        if (mobileInputButton != null)
        {
            // WebGL上でもモバイルブラウザなら true を返す
            bool isMobile = Application.isMobilePlatform;
            mobileInputButton.SetActive(isMobile);
        }
    }
}