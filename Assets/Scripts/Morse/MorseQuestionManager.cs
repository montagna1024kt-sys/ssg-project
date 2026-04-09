using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems; // 追加：EventSystemを操作するために必要

/// <summary>
/// 出題、回答の照合、およびゲームの進行を管理するクラス
/// </summary>
public class MorseQuestionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MorseInputHandler inputHandler;
    [SerializeField] private TextMeshProUGUI questionText; 
    [SerializeField] private TextMeshProUGUI feedbackText; 

    [Header("Question Data")]
    [SerializeField] private string[] questionList = { "アキ", "スカウト", "ソナエヨツネニ", "タカ" };
    
    private int currentQuestionIndex = 0;
    private string currentTargetWord;
    private bool isSuccess = false;

    void Start()
    {
        currentQuestionIndex = 0;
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
            questionText.text = "全問終了！";
            feedbackText.text = "お疲れ様でした！";
            return;
        }

        isSuccess = false;
        currentTargetWord = questionList[currentQuestionIndex];
        questionText.text = $"お題：{currentTargetWord}";
        feedbackText.text = "";
        
        if (inputHandler != null)
        {
            inputHandler.ResetInput();
            inputHandler.IsInputLocked = false; 
        }
    }

    void Update()
    {
        if (inputHandler == null || isSuccess) return;

        string currentInput = inputHandler.FullInputString;

        // 正解判定
        if (currentInput == currentTargetWord)
        {
            StartCoroutine(HandleCorrectAnswer());
        }
        else if (currentInput.Length >= currentTargetWord.Length && !currentTargetWord.StartsWith(currentInput))
        {
            feedbackText.text = "<color=red>間違い！リセットしてね</color>";
        }
    }

    /// <summary>
    /// 正解時の演出と次問への遷移
    /// </summary>
    private IEnumerator HandleCorrectAnswer()
    {
        isSuccess = true;
        inputHandler.IsInputLocked = true; 
        
        feedbackText.text = "<color=yellow>正解！</color>";
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySE(SESoundType.Correct);

        yield return new WaitForSeconds(1.5f); 

        currentQuestionIndex++;
        StartNewQuestion();
    }

    /// <summary>
    /// リセットボタンから呼ばれる処理
    /// </summary>
    public void OnResetButtonClicked()
    {
        if (isSuccess) return; 
        
        // --- ここがバグ対策の肝 ---
        // ボタンからフォーカスを外すことで、スペースキーが「ボタン再押下」として認識されるのを防ぐ
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        if (inputHandler != null)
        {
            inputHandler.ResetInput();
            feedbackText.text = "リセットしました";
        }
    }
}