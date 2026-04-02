using UnityEngine;
using System.Collections;

/// <summary>
/// 指定された文字列をモールス信号（音・光）として自動再生するクラス
/// </summary>
public class MorsePlayLogic : MonoBehaviour
{
    [Header("Playback Settings")]
    [SerializeField] private float playUnitTime = 0.2f; // 再生時の速度 T

    /// <summary>
    /// 文字列を受け取り、再生コルーチンを開始する
    /// </summary>
    public void PlayText(string text)
    {
        StopAllCoroutines(); // 二重再生防止
        StartCoroutine(PlaySequence(text));
    }

    /// <summary>
    /// 文字列 -> 符号変換 -> 音光再生 の一連の流れ
    /// </summary>
    private IEnumerator PlaySequence(string text)
    {
        if (MorseConverter.Instance == null || AudioManager.Instance == null) yield break;

        foreach (char c in text)
        {
            // 1. 文字に対応する信号（例：「・－」）を取得
            string signal = MorseConverter.Instance.GetSignal(c.ToString());
            
            // 辞書にない文字（スペース等）は一拍置いて次へ
            if (string.IsNullOrEmpty(signal)) {
                yield return new WaitForSeconds(playUnitTime * 4.0f); // 語間空白
                continue;
            }

            // 2. 信号を一つずつ再生
            foreach (char s in signal)
            {
                AudioManager.Instance.StartSignal();

                // 短符なら1T、長符なら3T待機
                if (s == '・') yield return new WaitForSeconds(playUnitTime);
                else if (s == '－') yield return new WaitForSeconds(playUnitTime * 3.0f);

                AudioManager.Instance.StopSignal();

                // 符号内の隙間は 1T
                yield return new WaitForSeconds(playUnitTime);
            }

            // 3. 文字間の隙間（合計 3T。符号末尾ですでに1T待っているので、追加で2T待機）
            yield return new WaitForSeconds(playUnitTime * 2.0f);
        }
    }
}