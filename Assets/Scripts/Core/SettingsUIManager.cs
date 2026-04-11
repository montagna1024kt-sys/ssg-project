using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 【設定画面UI制御クラス】
/// UIの変更を即座にゲームロジック（速度・ガイド・出題数）へ反映する
/// </summary>
public class SettingsUIManager : MonoBehaviour
{
    // ==========================================
    // ■ 参照項目
    // ==========================================
    [Header("Logic References")]
    [SerializeField] private MorseInputHandler inputHandler;
    [SerializeField] private MorseQuestionManager questionManager;

    [Header("UI Components")]
    [SerializeField] private Slider speedSlider;
    [SerializeField] private Slider bufferSlider;
    [SerializeField] private Toggle guideToggle; 
    [SerializeField] private TMP_InputField questionCountField; 

    // ==========================================
    // ■ 初期化とリスナー登録
    // ==========================================
    void Start()
    {
        // 現在の値をUI要素に反映
        if (inputHandler != null)
        {
            speedSlider.value = inputHandler.unitTime;
            bufferSlider.value = inputHandler.buffer;
        }

        if (questionManager != null)
        {
            if (guideToggle != null)
            {
                guideToggle.isOn = questionManager.isGuideActive;
                guideToggle.onValueChanged.AddListener(OnGuideToggleChanged);
            }
            if (questionCountField != null)
            {
                questionCountField.text = questionManager.questionCount.ToString();
                questionCountField.onEndEdit.AddListener(OnQuestionCountChanged);
            }
        }

        // スライダーの変更を監視
        speedSlider.onValueChanged.AddListener(OnSpeedChanged);
        bufferSlider.onValueChanged.AddListener(OnBufferChanged);
    }

    // ==========================================
    // ■ UIコールバック処理
    // ==========================================
    private void OnGuideToggleChanged(bool isOn)
    {
        if (questionManager != null)
        {
            questionManager.isGuideActive = isOn;
            questionManager.GenerateGuideText(); // 表示をリアルタイム更新
        }
    }

    private void OnQuestionCountChanged(string value)
    {
        if (int.TryParse(value, out int count) && questionManager != null)
        {
            questionManager.questionCount = Mathf.Max(1, count);
        }
    }

    private void OnSpeedChanged(float value)
    {
        if (inputHandler != null) inputHandler.unitTime = value;
    }

    private void OnBufferChanged(float value)
    {
        if (inputHandler != null) inputHandler.buffer = value;
    }
}