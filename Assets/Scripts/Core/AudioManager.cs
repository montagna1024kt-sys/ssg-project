using UnityEngine;

public enum SESoundType { Correct, Incorrect, Signal, ButtonClick, GameStart }

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource seSource;
    [SerializeField] private AudioSource signalSource; // モールス音専用

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private AudioClip correctSE;
    [SerializeField] private AudioClip incorrectSE;
    [SerializeField] private AudioClip buttonClickSE;
    [SerializeField] private AudioClip gameStartSE;
    [SerializeField] private AudioClip morseSignalClip;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        // BGMの初期設定と再生
        if (bgmSource != null && bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    // --- 音量設定 ---
    public void SetBGMVolume(float volume) { if (bgmSource != null) bgmSource.volume = volume; }
    public void SetSEVolume(float volume) 
    { 
        if (seSource != null) seSource.volume = volume;
        if (signalSource != null) signalSource.volume = volume;
    }

    // --- 再生制御 ---
    public void PlaySE(SESoundType type)
    {
        AudioClip clip = null;
        switch (type)
        {
            case SESoundType.Correct: clip = correctSE; break;
            case SESoundType.Incorrect: clip = incorrectSE; break;
            case SESoundType.ButtonClick: clip = buttonClickSE; break;
            case SESoundType.GameStart: clip = gameStartSE; break;
        }

        // --- ここに安全対策を追加 ---
        if (clip == null)
        {
            Debug.LogWarning($"AudioManager: {type} の AudioClip が設定されていません！");
            return; 
        }
        // --------------------------

        if (seSource != null)
        {
            seSource.PlayOneShot(clip);
        }
    }

    public void StartSignal()
    {
        if (signalSource != null && morseSignalClip != null && !signalSource.isPlaying)
        {
            signalSource.clip = morseSignalClip;
            signalSource.loop = true;
            signalSource.Play();
        }
    }

    public void StopSignal() { if (signalSource != null) signalSource.Stop(); }

    /// <summary>
    /// インスペクターのOnClickから呼ぶためのメソッド（引数なし）
    /// </summary>
    public void PlayButtonClickSE()
    {
        PlaySE(SESoundType.ButtonClick);
    }

    /// <summary>
    /// インスペクターから数字（int）で音を指定して鳴らす用
    /// 0=Correct, 1=Incorrect, 2=Signal, 3=ButtonClick, 4=GameStart
    /// </summary>
    public void PlaySEByIndex(int index)
    {
        PlaySE((SESoundType)index);
}
}