using UnityEngine;

/// <summary>
/// ゲーム全体の進行状態（State）を管理するメインクラス
/// </summary>
public enum GameState {
    Top,
    Explain,
    ModeSelect,
    MorsePlay,
    SemaphorePlay,
    Result,
    Settings,
    Credit
}

public class GameMain : MonoBehaviour {
    // 現在のステートを外部から参照可能にする
    public GameState CurrentState { get; private set; }

    [SerializeField] private UIManager uiManager;

    void Start() {
       // Debug.Log("Top mode meirei");
        // ゲーム起動時はTOP画面から開始
        ChangeState(GameState.Top);
        //Debug.Log("Fini Top mode meirei");
        
    }

    /// <summary>
    /// ゲームの状態を変更し、UIの表示を同期させる
    /// </summary>
    public void ChangeState(GameState newState) {
        CurrentState = newState;
        Debug.Log(", new:"+newState);

        // UIManagerにパネルの切り替えを命令
        if (uiManager != null) {
           // Debug.Log("showpanel");
            uiManager.ShowPanel(newState);
            
        }
    }

    // --- Button Click Events (Inspectorから紐付け用) ---

    public void OnStartButtonClicked() {
        ChangeState(GameState.ModeSelect);
    }

    public void OnMorseModeSelected() {
        ChangeState(GameState.MorsePlay);
    }

    public void OnSettingsButtonClicked() {
        ChangeState(GameState.Settings);
    }

    public void OnBackToTopClicked() {
        ChangeState(GameState.Top);
    }

    public void OnEXButtonClicked() {
        ChangeState(GameState.Explain);
    }

        public void OnCreditClicked() {
        ChangeState(GameState.Credit);
    }
}