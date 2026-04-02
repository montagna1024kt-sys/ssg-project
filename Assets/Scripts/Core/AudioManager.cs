using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// SEの種類を定義
/// </summary>
public enum SESoundType { Correct, Incorrect, Click }

/// <summary>
/// 音響と光学信号を一括管理するクラス
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Components")]
    [SerializeField] private AudioSource signalSource; // モールス音用
    [SerializeField] private AudioSource seSource;     // システムSE用
    [SerializeField] private AudioClip toneClip; 

    [Header("SE Clips")]
    [SerializeField] private AudioClip correctSE;
    [SerializeField] private AudioClip incorrectSE;

    [Header("Visual Components")]
    [SerializeField] private Image signalLight; 
    [SerializeField] private Color onColor = Color.yellow; 
    [SerializeField] private Color offColor = Color.black;  

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (signalSource == null) signalSource = GetComponent<AudioSource>();
        signalSource.playOnAwake = false;
        
        // SE用のAudioSourceが設定されていなければ追加
        if (seSource == null) seSource = gameObject.AddComponent<AudioSource>();
    }

    /// <summary>
    /// システム音（正解・不正解など）を単発再生する
    /// </summary>
    public void PlaySE(SESoundType type)
    {
        AudioClip clip = null;
        switch (type)
        {
            case SESoundType.Correct: clip = correctSE; break;
            case SESoundType.Incorrect: clip = incorrectSE; break;
        }

        if (clip != null && seSource != null)
        {
            seSource.PlayOneShot(clip);
        }
    }

    public void StartSignal()
    {
        if (signalSource != null && toneClip != null)
        {
            signalSource.clip = toneClip;
            signalSource.loop = true;
            signalSource.Play();
        }
        if (signalLight != null) signalLight.color = onColor;
    }

    public void StopSignal()
    {
        if (signalSource != null) signalSource.Stop();
        if (signalLight != null) signalLight.color = offColor;
    }
}