using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 音響と光学信号（画面の点滅）を一括管理するクラス
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Components")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip toneClip; // 発振音

    [Header("Visual Components (Optical Morse)")]
    [SerializeField] private Image signalLight; // 光るUIパネル（Image）
    [SerializeField] private Color onColor = Color.yellow; // 点灯時の色
    [SerializeField] private Color offColor = Color.black;  // 消灯時の色

    void Awake()
    {
        // シングルトンパターンの設定
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // AudioSourceの初期設定
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    /// <summary>
    /// 音と光の信号出力を開始
    /// </summary>
    public void StartSignal()
    {
        // 音の再生（ループさせて鳴らし続ける）
        if (audioSource != null && toneClip != null)
        {
            audioSource.clip = toneClip;
            audioSource.loop = true;
            audioSource.Play();
        }

        // 光（UI）の点灯
        if (signalLight != null)
        {
            signalLight.color = onColor;
        }
    }

    /// <summary>
    /// 音と光の信号出力を停止
    /// </summary>
    public void StopSignal()
    {
        // 音の停止
        if (audioSource != null)
        {
            audioSource.Stop();
        }

        // 光（UI）の消灯
        if (signalLight != null)
        {
            signalLight.color = offColor;
        }
    }
}