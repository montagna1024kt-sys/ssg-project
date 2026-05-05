using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsUIManager : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Slider speedSlider;
    [SerializeField] private TextMeshProUGUI speedValueText; // 追加：値を表示するTMP
    [SerializeField] private Slider bufferSlider;
    [SerializeField] private TextMeshProUGUI bufferValueText; // 追加：値を表示するTMP
    
    [Header("Audio Settings")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider seSlider;

    [Header("Guide Settings")]
    [SerializeField] private Toggle guideToggle; // 追加：ガイド用のToggle

    [Header("Logic References")]
    [SerializeField] private MorseInputHandler inputHandler;
    [SerializeField] private MorseQuestionManager questionManager;

    void Start()
    {
        // 初期値の反映
        if (inputHandler != null)
        {
            speedSlider.value = inputHandler.unitTime;
            bufferSlider.value = inputHandler.buffer;
            UpdateSliderTexts();
        }

        if (questionManager != null && guideToggle != null)
        {
            guideToggle.isOn = questionManager.ShowGuide;
        }

        // リスナー登録
        speedSlider.onValueChanged.AddListener(OnSpeedChanged);
        bufferSlider.onValueChanged.AddListener(OnBufferChanged);
        bgmSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
        seSlider.onValueChanged.AddListener(OnSEVolumeChanged);
        guideToggle.onValueChanged.AddListener(OnGuideToggleChanged);
    }

    private void OnSpeedChanged(float value)
    {
        if (inputHandler != null) inputHandler.unitTime = value;
        if (speedValueText != null) speedValueText.text = value.ToString("F2") + "s";
    }

    private void OnBufferChanged(float value)
    {
        if (inputHandler != null) inputHandler.buffer = value;
        if (bufferValueText != null) bufferValueText.text = value.ToString("F2") + "s";
    }

    private void OnBGMVolumeChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetBGMVolume(value);
    }

    private void OnSEVolumeChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSEVolume(value);
    }

    private void UpdateSliderTexts()
    {
        if (speedValueText != null) speedValueText.text = speedSlider.value.ToString("F2") + "s";
        if (bufferValueText != null) bufferValueText.text = bufferSlider.value.ToString("F2") + "s";
    }

    private void OnGuideToggleChanged(bool isOn)
    {
        //Debug.Log("toggle"+isOn);
        if (questionManager != null)
        {
            questionManager.ShowGuide = isOn;
        }
    }
}