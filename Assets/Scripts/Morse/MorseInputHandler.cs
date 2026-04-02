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

    private StringBuilder currentSignalBuffer = new StringBuilder(); 
    public string FullInputString { get; private set; } 

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) StartPress();
        if (Input.GetKeyUp(KeyCode.Space)) EndPress();

        // 3T以上経過で確定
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
        // InstanceのNullチェックを追加して安全に呼び出し
        if (MorseConverter.Instance == null)
        {
            Debug.LogError("MorseConverterが見つかりません。GameManagerにアタッチされているか確認してください。");
            return;
        }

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

    public void ResetInput()
    {
        FullInputString = "";
        currentSignalBuffer.Clear();
        hasPendingSignal = false;
        if (fullTextDisplay != null) fullTextDisplay.text = "";
        if (bufferText != null) bufferText.text = "";
    }
}