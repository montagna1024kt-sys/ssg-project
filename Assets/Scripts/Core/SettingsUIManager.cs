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

    [Header("UI Elements")]
    [SerializeField] private Slider speedSlider;
    [SerializeField] private TextMeshProUGUI speedValueText;
    [SerializeField] private Slider bufferSlider;
    [SerializeField] private TextMeshProUGUI bufferValueText;

    void Start()
    {
        // 1. スライダーの初期値を現在のロジックの値に合わせる
        if (inputHandler != null)
        {
            speedSlider.value = inputHandler.unitTime;
            bufferSlider.value = inputHandler.buffer;
        }

        // 2. 値が変更されたときのリスナーを登録
        speedSlider.onValueChanged.AddListener(OnSpeedChanged);
        bufferSlider.onValueChanged.AddListener(OnBufferChanged);
        
        UpdateLabels();
    }

    /// <summary>
    /// 速度(T)が変更されたときの処理
    /// </summary>
    private void OnSpeedChanged(float value)
    {
        if (inputHandler != null) inputHandler.unitTime = value;
        UpdateLabels();
    }

    /// <summary>
    /// 誤差(B)が変更されたときの処理
    /// </summary>
    private void OnBufferChanged(float value)
    {
        if (inputHandler != null) inputHandler.buffer = value;
        UpdateLabels();
    }

    /// <summary>
    /// UI上のテキスト表示を現在のスライダー値に更新
    /// </summary>
    private void UpdateLabels()
    {
        if (speedValueText != null) speedValueText.text = speedSlider.value.ToString("F2") + "s";
        if (bufferValueText != null) bufferValueText.text = bufferSlider.value.ToString("F2") + "s";
    }
}