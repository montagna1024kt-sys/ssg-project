using UnityEngine;

public enum GameMode { Practice, Practical }
public enum Difficulty { Intro, Advanced, Demon }

/// <summary>
/// 【モード選択管理クラス】
/// プレイヤーが選んだモードと難易度をQuestionManagerに伝える
/// </summary>
public class ModeSelectManager : MonoBehaviour
{
    [SerializeField] private MorseQuestionManager questionManager;

    // --- 練習モード（50音を1つずつ） ---
    public void SelectPracticeMode()
    {
        if (questionManager == null) return;
        questionManager.SetSessionSettings(GameMode.Practice, Difficulty.Intro);
        UIManager.Instance.ShowPanel(GameState.MorsePlay);
    }

    // --- 実践モード：入門 ---
    public void SelectPracticalIntro()
    {
        StartPractical(Difficulty.Intro);
    }

    // --- 実践モード：発展 ---
    public void SelectPracticalAdvanced()
    {
        StartPractical(Difficulty.Advanced);
    }

    // --- 実践モード：鬼 ---
    public void SelectPracticalDemon()
    {
        StartPractical(Difficulty.Demon);
    }

    private void StartPractical(Difficulty diff)
    {
        if (questionManager == null) return;
        questionManager.SetSessionSettings(GameMode.Practical, diff);
        UIManager.Instance.ShowPanel(GameState.MorsePlay);
    }
}