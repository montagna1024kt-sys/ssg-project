using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Morse Sounds")]
    [SerializeField] private AudioClip shortTone;    // short.wav (0.7s)
    [SerializeField] private AudioClip longTone;     // long.wav (1.4s)
    [SerializeField] private AudioClip shortSilence;  // non_s_short.wav
    [SerializeField] private AudioClip longSilence;   // non_s_long.wav

    private AudioSource audioSource;

    void Awake()
    {
        // シングルトン化（どこからでも AudioManager.Instance で呼べるようにする）
        if (Instance == null) { Instance = this; }
        
        audioSource = GetComponent<AudioSource>();

        // WebGL対策：起動時にオーディオデータをメモリにロードしておく
        shortTone.LoadAudioData();
        longTone.LoadAudioData();
    }

    // 手動入力用：音を開始
    public void PlayTone()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.clip = longTone; // 長符用の音をループさせて使うのが効率的
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    // 手動入力用：音を停止
    public void StopTone()
    {
        audioSource.Stop();
        audioSource.loop = false;
    }

    // 自動再生用（受信練習などで使用）
    public void PlayShort() { audioSource.PlayOneShot(shortTone); }
    public void PlayLong() { audioSource.PlayOneShot(longTone); }


    //光関係の同期用実装
    [Header("Visual Signal")]
    [SerializeField] private UnityEngine.UI.Image signalLight; // 画面上で光るUI
    [SerializeField] private Color onColor = Color.yellow;
    [SerializeField] private Color offColor = Color.black;

    // 音と光を同時に開始
    public void StartSignal()
    {
        // 音
        PlayTone(); 
        // 光
        if (signalLight != null) signalLight.color = onColor;
    }

    // 音と光を同時に停止
    public void StopSignal()
    {
        StopTone();
        if (signalLight != null) signalLight.color = offColor;
    }
}
