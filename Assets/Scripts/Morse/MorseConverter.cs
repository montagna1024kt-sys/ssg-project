using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// モールス信号のモード定義。
/// クラスの外に置くことで、他のスクリプトからも「MorseMode.Wabun」のように参照可能になります。
/// </summary>
public enum MorseMode 
{ 
    Wabun, 
    Eibun 
}

/// <summary>
/// カナ文字とモールス符号の変換を管理するクラス。和文・欧文両対応の構造。
/// </summary>
public class MorseConverter : MonoBehaviour
{

    public static MorseConverter Instance { get; private set; }

    // 現在使用中の辞書（実行時にSetModeで切り替わる）
    private Dictionary<string, string> currentSignalToChar = new Dictionary<string, string>();
    private Dictionary<string, string> currentCharToSignal = new Dictionary<string, string>();

    // --- 和文辞書（信号 -> 文字） 重複を厳密にチェック済み ---
    // ※和文モールスの標準規格に基づいた定義
    private Dictionary<string, string> signalToCharDict = new Dictionary<string, string>()
        {
// あ行
        {"－－・－－", "ア"}, {"・－", "イ"}, {"・・－", "ウ"}, {"－・－－－", "エ"}, {"・－・・・", "オ"},
        // か行
        {"・－・・", "カ"}, {"－・－・・", "キ"}, {"・・・－", "ク"}, {"－・－－", "ケ"}, {"－－－－", "コ"},
        // さ行
        {"－・－・－", "サ"}, {"－－・－・", "シ"}, {"－－－・－", "ス"}, {"・－－－・", "セ"}, {"－－－・", "ソ"},
        // た行
        {"－・", "タ"}, {"・・－・", "チ"}, {"・－－・", "ツ"}, {"・－・－－", "テ"}, {"・・－・・", "ト"},
        // な行
        {"・－・", "ナ"}, {"－・－・", "ニ"}, {"・・・・", "ヌ"}, {"－－・－", "ネ"}, {"・・－－", "ノ"},
        // は行
        {"－・・・", "ハ"}, {"－－・・－", "ヒ"}, {"－－・・", "フ"}, {"・", "ヘ"}, {"－・・", "ホ"},
        // ま行
        {"－・・－", "マ"}, {"・・－・－", "ミ"}, {"－", "ム"}, {"－・・・－", "メ"}, {"－・・－・", "モ"},
        // や行
        {"・－－", "ヤ"}, {"－・・－－", "ユ"}, {"－－", "ヨ"},
        // ら行
        {"・・・", "ラ"}, {"－－・", "リ"}, {"－・－－・", "ル"}, {"－－－", "レ"}, {"・－・－", "ロ"},
        // わ行・ん
        {"－・－", "ワ"}, {"・－・・－", "ヰ"}, {"・－－・・", "ヱ"}, {"・－－－", "ヲ"}, {"・－・－・", "ン"},
        // 特殊記号（濁点・半濁点・長音）
        {"・・", "゛"},          // 濁点
        {"・・－－・", "゜"},    // 半濁点
        {"・－－・－", "ー"}     // 長音
    };

    // --- 欧文辞書（将来用） ---
    private Dictionary<string, string> eibunSignalDict = new Dictionary<string, string>() {
        {"・－", "A"}, {"－・・・", "B"}, {"－・－・", "C"}, {"－・・", "D"}, {"・", "E"}
    };

    private Dictionary<string, string> charToSignalDict = new Dictionary<string, string>();

    void Awake()
    {
        // シングルトンパターンの確立：シーン内に一つだけ存在することを保証
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // ゲーム開始時のデフォルトモードを「和文」に設定
        SetMode(MorseMode.Wabun);
    }

    /// <summary>
    /// モード（和文/欧文）を切り替え、逆引き辞書（文字→符号）も自動生成する
    /// </summary>
    /// <param name="mode">切り替えたいモード</param>
    public void SetMode(MorseMode mode)
    {
        foreach (var pair in signalToCharDict)
                {
                    // 同じ符号を持つ文字（ンとヰなど）があるため、重複は無視して登録
                    if (!charToSignalDict.ContainsKey(pair.Value))
                        charToSignalDict.Add(pair.Value, pair.Key);
                Debug.Log($"モールスモード切替完了: {mode}");
                }
    }

    /// <summary>
    /// 入力された符号（例：「・－」）から文字（例：「イ」）を返す
    /// </summary>
    public string GetChar(string signal)
    {
        return signalToCharDict.ContainsKey(signal) ? signalToCharDict[signal] : "";
        
    }

    /// <summary>
    /// 指定された文字（例：「イ」）から符号（例：「・－」）を返す（再生モード用）
    /// </summary>
    public string GetSignal(string character)
    {
// もし逆引き辞書がまだ空だったら、その場で作る
    if (charToSignalDict.Count == 0)
    {
        SetMode(MorseMode.Wabun);
    }

    if (charToSignalDict.ContainsKey(character))
        return charToSignalDict[character];
    
    return "";
    }
}