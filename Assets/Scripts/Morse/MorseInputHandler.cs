using UnityEngine;
using System.Text;
using TMPro;

/// <summary>
/// モールス信号の入力を管理し、短符・長符・文字区切りを判定するクラス
/// </summary>
public class MorseInputHandler : MonoBehaviour
{
    [Header("Settings")]
    public float unitTime = 0.2f; 
    public float buffer = 0.05f;  

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI bufferText;    
    [SerializeField] private TextMeshProUGUI fullTextDisplay; 

    private float pressStartTime;    
    private float releaseStartTime;  
    private bool isPressing = false; 
    private bool hasPendingSignal = false; 
    
    // 正解演出中などに入力を受け付けないためのフラグ
    public bool IsInputLocked { get; set; } = false;

    private StringBuilder currentSignalBuffer = new StringBuilder(); 
    public string FullInputString { get; private set; } = ""; 

    void Update()
    {
        // 入力ロック中は処理しない
        if (IsInputLocked) return;

        if (Input.GetKeyDown(KeyCode.Space)) StartPress();
        if (Input.GetKeyUp(KeyCode.Space)) EndPress();

        if (!isPressing && hasPendingSignal)
        {
            float idleTime = Time.time - releaseStartTime;
            if (idleTime >= (unitTime * 3.0f) - buffer)
            {
                ConfirmCharacter();
            }
        }
    }

    public void StartPress()
    {
        if (IsInputLocked) return;
        pressStartTime = Time.time;
        isPressing = true;
        hasPendingSignal = true;
        if (AudioManager.Instance != null) AudioManager.Instance.StartSignal();
    }

    public void EndPress()
    {
        if (!isPressing) return;
        float duration = Time.time - pressStartTime;
        releaseStartTime = Time.time;
        isPressing = false;
        if (AudioManager.Instance != null) AudioManager.Instance.StopSignal();

        float separator = unitTime * 2.0f; 
        if (duration >= separator - buffer) {
            currentSignalBuffer.Append("－");
        } else if (duration > 0.05f) { 
            currentSignalBuffer.Append("・");
        }
        UpdateBufferUI();
    }

    private void ConfirmCharacter()
    {
        if (MorseConverter.Instance == null) return;

        string result = MorseConverter.Instance.GetChar(currentSignalBuffer.ToString());
        FullInputString += result;

        if (fullTextDisplay != null) fullTextDisplay.text = FullInputString;

        currentSignalBuffer.Clear();
        UpdateBufferUI();
        hasPendingSignal = false;
    }

    private void UpdateBufferUI()
    {
        if (bufferText != null) bufferText.text = currentSignalBuffer.ToString();
    }

    /// <summary>
    /// 現在の入力を完全に消去する（リセットボタン・問題遷移用）
    /// </summary>
    public void ResetInput()
    {
        FullInputString = "";
        currentSignalBuffer.Clear();
        hasPendingSignal = false;
        isPressing = false; // 押しっぱなし状態も解除
        
        if (fullTextDisplay != null) fullTextDisplay.text = "";
        if (bufferText != null) bufferText.text = "";
        if (AudioManager.Instance != null) AudioManager.Instance.StopSignal();
    }
}