using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// GameMain.cs の基本骨格案
// 1. enumはクラスの外に出しておくと、他のスクリプトからも使いやすくなります
public enum GameState {
    Top,
    ModeSelect,
    MorsePlay,
    SemaphorePlay,
    Result,
    Settings
}

public class GameMain : MonoBehaviour {
    // 2. プロパティの末尾にセミコロンは不要ですが、中身の get; set; には必要です
    public GameState CurrentState { get; private set; }

    // UIManagerへの参照（あとでInspectorからアタッチします）
    [SerializeField] private UIManager uiManager;

    void Start() {
        // 起動時はTOP画面から
        ChangeState(GameState.Top);
    }

    public void ChangeState(GameState newState) {
        ResetState(); 
        CurrentState = newState;

        // UIを切り替える（UIManager側のメソッドを呼び出す）
        if (uiManager != null) {
            uiManager.ShowPanel(newState);
        }
    }

    private void ResetState() {
        // ゲーム変数の初期化などをここに書く
    }

    // --- ボタンから呼び出すためのメソッド群 ---

    public void OnStartButtonClicked() {
        ChangeState(GameState.ModeSelect);
    }

    public void OnMorseModeSelected() {
        ChangeState(GameState.MorsePlay);
    }

    public void OnBackToTopClicked() {
        ChangeState(GameState.Top);
    }
}