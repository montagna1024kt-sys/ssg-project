using UnityEngine;

public class MorseInputHandler : MonoBehaviour
{
    private float pressStartTime;
    private bool isPressing = false;

    // 定数：短符（T）の基準秒数（あとで設定可能にする）
    [SerializeField] private float unitTime = 0.2f;

    void Update()
    {
        // GameMainがMorsePlay状態の時だけ入力を受け付ける
        // (本来はGameMainの参照が必要ですが、まずはロジックのみ)

        if (Input.GetKeyDown(KeyCode.Space)) {
            StartPress();
        }

        if (Input.GetKeyUp(KeyCode.Space)) {
            EndPress();
        }
    }

    public void StartPress()
    {
        pressStartTime = Time.time;
        isPressing = true;
        // SEを鳴らす処理
        // 音を鳴らす
        if (AudioManager.Instance != null) {
            AudioManager.Instance.PlayTone();
        }
    }

    public void EndPress()
    {
        if (!isPressing) return;

        float duration = Time.time - pressStartTime;
        isPressing = false;

        // 音を止める
        if (AudioManager.Instance != null) {
            AudioManager.Instance.StopTone();
        }
        
        // 仕様書に基づいた判定：Tの2倍以上なら長符
        if (duration >= unitTime * 2.0f) {
            Debug.Log("長符 (ー)");
        } else {
            Debug.Log("短符 (・)");
        }
    }
}
