using UnityEngine;

public class MorseInputHandler : MonoBehaviour
{
    [Header("Settings")]
    public float unitTime = 0.2f; // T (基準速度)
    public float buffer = 0.05f;  // B (許容誤差)

    private float pressStartTime;
    private bool isPressing = false;

    void Update()
    {
        // キーボード入力（スペースキー）の受付
        if (Input.GetKeyDown(KeyCode.Space)) StartPress();
        if (Input.GetKeyUp(KeyCode.Space)) EndPress();
    }

    public void StartPress()
    {
        pressStartTime = Time.time;
        isPressing = true;
        
        // 音と光を開始
        if (AudioManager.Instance != null) AudioManager.Instance.StartSignal();
    }

    public void EndPress()
    {
        if (!isPressing) return;

        float duration = Time.time - pressStartTime;
        isPressing = false;

        // 音と光を停止
        if (AudioManager.Instance != null) AudioManager.Instance.StopSignal();

        // 判定ロジック：Tの2倍を境界線にする
        float separator = unitTime * 2.0f; 

        if (duration >= separator - buffer) {
            Debug.Log("長符 (－)");
        } else if (duration > 0.05f) { // チャタリング防止
            Debug.Log("短符 (・)");
        }
    }
}