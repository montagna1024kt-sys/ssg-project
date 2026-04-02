using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 設定画面のUI入力をロジックに反映させるクラス
/// </summary>
public class SettingsUIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MorseInputHandler inputHandler;
    [SerializeField] private MorsePlayLogic playLogic;

    [Header("UI Elements")]
    [SerializeField] private Slider speedSlider;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private Slider bufferSlider;
    [SerializeField] private TextMeshProUGUI bufferText;

    void Start()
    {
        // スライダーの初期値をスクリプトの初期値に合わせる
        if (inputHandler != null)
        {
            speedSlider.value = inputHandler.unitTime;
            bufferSlider.value = inputHandler.buffer;
        }

        // 値が変わった時のイベントを登録
        speedSlider.onValueChanged.AddListener(OnSpeedChanged);
        bufferSlider.onValueChanged.AddListener(OnBufferChanged);
        
        UpdateLabels();
    }

    private void OnSpeedChanged(float value)
    {
        inputHandler.unitTime = value;
        // playLogic.unitTime = value; // 受信モードの速度も合わせる場合
        UpdateLabels();
    }

    private void OnBufferChanged(float value)
    {
        inputHandler.buffer = value;
        UpdateLabels();
    }

    private void UpdateLabels()
    {
        speedText.text = $"速度(T): {speedSlider.value:F2}s";
        bufferText.text = $"許容誤差(B): {bufferSlider.value:F2}s";
    }
}