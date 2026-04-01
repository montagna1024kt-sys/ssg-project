using UnityEngine;
using System.Collections.Generic;

public enum MorseMode { Wabun, Eibun }

public class MorseConverter : MonoBehaviour
{
    public static MorseConverter Instance;

    private Dictionary<string, string> currentSignalToChar = new Dictionary<string, string>();
    private Dictionary<string, string> currentCharToSignal = new Dictionary<string, string>();

    // 和文辞書（信号 -> 文字）
    private Dictionary<string, string> wabunSignalDict = new Dictionary<string, string>() {
        {"・－", "イ"}, {"－・－・", "ロ"}, {"－・・・", "ハ"}, {"－・－・", "ニ"}, {"－・・", "ホ"},
        {"・", "ヘ"}, {"・・－・・", "ト"}, {"・・－・", "チ"}, {"－－・", "リ"}, {"・・・・", "ヌ"},
        {"－・－－・", "ル"}, {"・－・－・", "ヲ"}, {"－・－", "ワ"}, {"・－・・", "カ"}, {"－－", "ヨ"},
        {"－・", "タ"}, {"－－－", "レ"}, {"－－－・", "ソ"}, {"・－－・", "ツ"}, {"－－・－", "ネ"},
        {"・－・", "ナ"}, {"・・・", "ラ"}, {"－", "ム"}, {"・・－", "ウ"}, {"・－・・－", "ヰ"},
        {"・・－－", "ノ"}, {"・－・・・", "オ"}, {"・・・－", "ク"}, {"・－－", "ヤ"}, {"－・・－", "マ"},
        {"－・－－", "ケ"}, {"－－・・", "フ"}, {"－－－－", "コ"}, {"－・－－－", "エ"}, {"・－・－－", "テ"},
        {"－－・－－", "ア"}, {"－・－・－", "サ"}, {"－・－・・", "キ"}, {"－・・－－", "ユ"}, {"－・・・－", "メ"},
        {"・・－・－", "ミ"}, {"－－・－・", "シ"}, {"・－・・", "ヱ"}, {"－－・・－", "ヒ"}, {"－・・－・", "モ"},
        {"・－－－・", "セ"}, {"－－－・－", "ス"}, {"・－・－・", "ン"}, {"・・", "゛"}, {"・・－－・", "゜"}
    };

    // 欧文辞書（信号 -> 文字）例
    private Dictionary<string, string> eibunSignalDict = new Dictionary<string, string>() {
        {"・－", "A"}, {"－・・・", "B"}, {"－・－・", "C"}, {"－・・", "D"}
    };

    void Awake() { Instance = this; SetMode(MorseMode.Wabun); }

    public void SetMode(MorseMode mode) {
        currentSignalToChar = (mode == MorseMode.Wabun) ? wabunSignalDict : eibunSignalDict;
        // 逆引き辞書の生成（自動再生用）
        currentCharToSignal.Clear();
        foreach (var pair in currentSignalToChar) {
            if (!currentCharToSignal.ContainsKey(pair.Value))
                currentCharToSignal.Add(pair.Value, pair.Key);
        }
    }

    public string GetChar(string signal) => currentSignalToChar.ContainsKey(signal) ? currentSignalToChar[signal] : "?";
    public string GetSignal(string character) => currentCharToSignal.ContainsKey(character.ToString()) ? currentCharToSignal[character.ToString()] : "";
}
