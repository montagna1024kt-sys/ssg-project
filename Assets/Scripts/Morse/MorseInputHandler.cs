using UnityEngine;
using System.Text;
using TMPro;
using System; // Action（イベント）を使用するために必要

/// <summary>
/// 【入力・符号判定クラス】
/// スペースキーの押下時間を計測し、「・」「－」の生成と「文字確定」の通知を行う
/// </summary>
public class MorseInputHandler : MonoBehaviour
{
    // ==========================================
    // ■ 設定・参照項目
    // ==========================================
    [Header("Settings")]
    public float unitTime = 0.2f; 
    public float buffer = 0.05f;  

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI bufferText;    // 打鍵中の符号表示
    [SerializeField] private TextMeshProUGUI fullTextDisplay; // 確定済み文字列の表示

    [SerializeField] private MorseLightController lightController; // ライトへの参照

    // ==========================================
    // ■ 状態管理・外部通知（イベント）
    // ==========================================
    public event Action OnInputStarted;     // 打鍵が始まった瞬間の通知
    public event Action OnCharacterConfirmed; // 文字が確定した瞬間の通知

    private float pressStartTime;    
    private float releaseStartTime;  
    private bool isPressing = false; 
    private bool hasPendingSignal = false; // 未確定の符号があるか
    
    public bool IsInputLocked { get; set; } = false; // 演出中の入力ロック

    private StringBuilder currentSignalBuffer = new StringBuilder(); 
    public string FullInputString { get; private set; } = ""; 

    // ==========================================
    // ■ メインループ：打鍵と自動確定の監視
    // ==========================================
    void Update()
    {
        if (IsInputLocked) return;

        // キーボード入力の監視（モバイルでもPCでの動作確認用に残すのが一般的）
        if (Input.GetKeyDown(KeyCode.Space)) StartPress();
        if (Input.GetKeyUp(KeyCode.Space)) EndPress();

        // 自動確定ロジック（ここは変更なし）
        if (!isPressing && hasPendingSignal)
        {
            float idleTime = Time.time - releaseStartTime;
            if (idleTime >= (unitTime * 3.0f) - buffer)
            {
                ConfirmCharacter();
            }
        }
    }

    // ==========================================
    // ■ 打鍵ロジック：音・光と時間の記録
    // ==========================================
    public void StartPress()
    {
        if (IsInputLocked || isPressing) return; // すでに押下中なら無視
        OnInputStarted?.Invoke(); // マネージャー側に「入力を始めた」と伝える

        pressStartTime = Time.time;
        isPressing = true;
        hasPendingSignal = true;

        // --- ここでライトを点灯！ ---
        if (lightController != null) lightController.SetLight(true);
        if (AudioManager.Instance != null) AudioManager.Instance.StartSignal();
    }

    public void EndPress()
    {
        if (!isPressing) return;
        float duration = Time.time - pressStartTime;
        releaseStartTime = Time.time;
        isPressing = false;
        // --- ここでライトを消灯！ ---
        if (lightController != null) lightController.SetLight(false);
        
        if (AudioManager.Instance != null) AudioManager.Instance.StopSignal();

        // 長さによる記号判定
        float separator = unitTime * 2.0f; 
        if (duration >= separator - buffer) {
            currentSignalBuffer.Append("－");
        } else if (duration > 0.05f) { 
            currentSignalBuffer.Append("・");
        }
        UpdateBufferUI();
    }

    // ==========================================
    // ■ 確定・リセット処理
    // ==========================================
    private void ConfirmCharacter()
    {
        if (MorseConverter.Instance == null) return;

        // 記号を文字に変換
        string result = MorseConverter.Instance.GetChar(currentSignalBuffer.ToString());
        FullInputString += result;

        if (fullTextDisplay != null) fullTextDisplay.text = FullInputString;

        currentSignalBuffer.Clear();
        UpdateBufferUI();
        hasPendingSignal = false;

        // 文字が確定したことをマネージャーに通知（判定タイミングの同期）
        OnCharacterConfirmed?.Invoke();
    }

    private void UpdateBufferUI()
    {
        if (bufferText != null) bufferText.text = currentSignalBuffer.ToString();
    }

    public void ResetInput()
    {
        FullInputString = "";
        currentSignalBuffer.Clear();
        hasPendingSignal = false;
        isPressing = false;
        if (fullTextDisplay != null) fullTextDisplay.text = "";
        if (bufferText != null) bufferText.text = "";
        if (AudioManager.Instance != null) AudioManager.Instance.StopSignal();
    }
}