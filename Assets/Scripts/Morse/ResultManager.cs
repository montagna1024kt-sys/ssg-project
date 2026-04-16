using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// 【リザルト画面管理クラス】
/// スコア計算とランク（進歩記章）の判定、UI表示を行う
/// </summary>
public class ResultManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI missText;
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI commentText;
    [SerializeField] private TextMeshProUGUI speedText; // 追加：1文字あたりの時間用

    // ==========================================
    // ■ リザルト表示メイン
    // ==========================================
    public void ShowResult(GameResultData data)
    {
        // タイム表示 (例: 12.34s)
        if (timeText != null) timeText.text = $"クリアタイム: {data.ClearTime:F2}s";
        
        // ミス回数表示
        if (missText != null) missText.text = $"ミス回数: {data.MissCount}回";

        // --- 追加：1文字あたりの打鍵速度の計算と表示 ---
        if (data.TotalChars > 0)
        {
            float timePerChar = data.ClearTime / data.TotalChars;
            if (speedText != null) speedText.text = $"打鍵速度: {timePerChar:F2}s / 文字";
        }

        // ランク判定と表示
        string rank = CalculateRank(data);
        if (rankText != null) rankText.text = rank;
        
        // コメント表示
        SetComment(rank);
    }

    // ==========================================
    // ■ ランク判定アルゴリズム（進歩記章）
    // ==========================================
    private string CalculateRank(GameResultData data)
    {
        // 1文字あたりの平均秒数を計算
        float timePerChar = data.ClearTime / data.TotalChars;

        // 【判定基準案】
        // S: ノーミス 且つ 1文字1.5秒以内
        // A: ミス1回以内 且つ 1文字2.5秒以内
        // B: ミス3回以内 且つ 1文字4.0秒以内
        // C: それ以外

        if (data.MissCount == 0 && timePerChar < 1.5f) return "S";
        if (data.MissCount <= 1 && timePerChar < 2.5f) return "A";
        if (data.MissCount <= 3 && timePerChar < 5.0f) return "B";
        return "C";
    }

    private void SetComment(string rank)
    {
        if (commentText == null) return;

        switch (rank)
        {
            case "S": commentText.text = "素晴らしい！通信兵の鑑です！"; break;
            case "A": commentText.text = "お見事！安定した打鍵でした。"; break;
            case "B": commentText.text = "ナイス！次はノーミスを目指そう。"; break;
            case "C": commentText.text = "練習あるのみ！備えよ常に。"; break;
        }
    }

    // ==========================================
    // ■ ボタンイベント
    // ==========================================
    public void OnBackToTitleClicked()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowPanel(GameState.Top);
        }
    }
}