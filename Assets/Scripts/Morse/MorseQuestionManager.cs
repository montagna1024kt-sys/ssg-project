using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// 出題、回答の照合、およびゲームの進行を管理するクラス
/// </summary>
public class MorseQuestionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MorseInputHandler inputHandler;
    [SerializeField] private TextMeshProUGUI questionText; // お題を表示するUI
    [SerializeField] private TextMeshProUGUI feedbackText; // 「正解！」「ハズレ」などを表示するUI

    [Header("Question Data")]
    [SerializeField] private string[] questionList = { "アキ", "スカウト", "ソナエヨツネニ", "タカ" };
    
    private int currentQuestionIndex = 0;
    private string currentTargetWord;

    void Start()
    {
        // 最初の問題を開始
        if (questionList.Length > 0)
        {
            StartNewQuestion();
        }
    }

    /// <summary>
    /// 新しい問題を表示し、入力をリセットする
    /// </summary>
    public void StartNewQuestion()
    {
        if (currentQuestionIndex >= questionList.Length)
        {
            // 全問終了
            questionText.text = "全問終了！";
            feedbackText.text = "お疲れ様でした！";
            return;
        }

        currentTargetWord = questionList[currentQuestionIndex];
        questionText.text = $"お題：{currentTargetWord}";
        feedbackText.text = "";
        
        // 入力ハンドラーをリセット
        if (inputHandler != null) inputHandler.ResetInput();
    }

    /// <summary>
    /// 入力が更新されるたびに、あるいは「確定」時に呼ばれる判定処理
    /// </summary>
    void Update()
    {
        if (inputHandler == null) return;

        // 入力された文字列がお題と一致するかチェック
        string currentInput = inputHandler.FullInputString;

        // 1. 完全一致した場合
        if (currentInput == currentTargetWord)
        {
            OnCorrectAnswer();
        }
        // 2. 入力の長さがお題を超えてしまった場合（間違い確定）
        else if (currentInput.Length >= currentTargetWord.Length && !currentTargetWord.StartsWith(currentInput))
        {
            // 不正解の演出（必要に応じて）
            feedbackText.text = "間違い！リセットしてね";
        }
    }

    /// <summary>
    /// 正解時の処理
    /// </summary>
    private void OnCorrectAnswer()
    {
        feedbackText.text = "<color=yellow>正解！</color>";
        
        // 正解音を鳴らす
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySE(SESoundType.Correct);

        // 少し待って次の問題へ（簡易的にIndexを進める）
        currentQuestionIndex++;
        Invoke(nameof(StartNewQuestion), 1.5f);
    }
}