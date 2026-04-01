// MorsePlayLogic.cs (新規作成)
using UnityEngine;
using System.Collections;

public class MorsePlayLogic : MonoBehaviour
{
    // 受信モードでの再生速度
    [SerializeField] private float playUnitTime = 0.2f;

    public void StartAutoPlay(string morseCode)
    {
        StartCoroutine(PlayMorseSequence(morseCode));
    }

    private IEnumerator PlayMorseSequence(string morseCode)
    {
        foreach (char c in morseCode)
        {
            if (c == '・') {
                AudioManager.Instance.StartSignal();
                yield return new WaitForSeconds(playUnitTime);
            } 
            else if (c == '－') {
                AudioManager.Instance.StartSignal();
                yield return new WaitForSeconds(playUnitTime * 3.0f);
            }
            else if (c == ' ') { // 文字間の空白
                yield return new WaitForSeconds(playUnitTime * 3.0f);
                continue;
            }

            AudioManager.Instance.StopSignal();
            yield return new WaitForSeconds(playUnitTime); // 符号間の空白
        }
    }
}