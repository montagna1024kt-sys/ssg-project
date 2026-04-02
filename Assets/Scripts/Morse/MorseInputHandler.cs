using UnityEngine;
using System.Text;

/// <summary>
/// モールス信号の入力を管理し、短符・長符・文字区切りを判定するクラス
/// </summary>
public class MorseInputHandler : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("短符(・)の基準時間 T")]
    public float unitTime = 0.2f; 
    [Tooltip("判定の許容誤差 B")]
    public float buffer = 0.05f;  

    private float pressStartTime;    // 押した瞬間の時間
    private float releaseStartTime;  // 離した瞬間の時間
    private bool isPressing = false; // 現在押されているか
    private bool hasPendingSignal = false; // まだ文字として確定していない符号があるか

    private StringBuilder currentSignalBuffer = new StringBuilder(); // 「・－」などの符号を一時保存
    public string FullInputString { get; private set; } // 変換済みの文字列（ア、イ、ウ...）

    void Update()
    {
        // 1. キーボード入力（スペースキー）の受付
        if (Input.GetKeyDown(KeyCode.Space)) StartPress();
        if (Input.GetKeyUp(KeyCode.Space)) EndPress();

        // 2. 文字区切り判定：離してから 3T 経過したら、現在の符号を文字に変換する
        if (!isPressing && hasPendingSignal)
        {
            float idleTime = Time.time - releaseStartTime;
            if (idleTime >= (unitTime * 3.0f) - buffer)
            {
                ConfirmCharacter();
            }
        }
    }

    /// <summary>
    /// 入力開始（音と光を開始し、時間を記録）
    /// </summary>
    public void StartPress()
    {
        pressStartTime = Time.time;
        isPressing = true;
        hasPendingSignal = true;

        // AudioManagerを通じて音と光を出す
        if (AudioManager.Instance != null) AudioManager.Instance.StartSignal();
    }

    /// <summary>
    /// 入力終了（音と光を止め、長さを判定）
    /// </summary>
    public void EndPress()
    {
        if (!isPressing) return;

        float duration = Time.time - pressStartTime;
        releaseStartTime = Time.time;
        isPressing = false;

        // 音と光を止める
        if (AudioManager.Instance != null) AudioManager.Instance.StopSignal();

        // 仕様書に基づいた判定ロジック：
        // 短符 T と 長符 3T の中間（2T）を境界線（separator）とする
        float separator = unitTime * 2.0f; 

        if (duration >= separator - buffer) {
            currentSignalBuffer.Append("－");
            Debug.Log("判定：長符 (－)");
        } else if (duration > 0.05f) { // 極端に短い入力（チャタリング）を除外
            currentSignalBuffer.Append("・");
            Debug.Log("判定：短符 (・)");
        }
    }

    /// <summary>
    /// 溜まった符号（・－等）を MorseConverter でカナ文字に変換して確定させる
    /// </summary>
    private void ConfirmCharacter()
    {
        if (MorseConverter.Instance == null) return;

        string result = MorseConverter.Instance.GetChar(currentSignalBuffer.ToString());
        FullInputString += result;

        Debug.Log($"文字確定：{currentSignalBuffer} -> {result} | 現在の全文：{FullInputString}");

        currentSignalBuffer.Clear();
        hasPendingSignal = false;
    }

    // デバッグ用：入力をリセットする機能（必要に応じてUIから呼ぶ）
    public void ResetInput()
    {
        FullInputString = "";
        currentSignalBuffer.Clear();
        hasPendingSignal = false;
    }
}