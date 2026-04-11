using UnityEngine;
using TMPro;
using System; // 【修正点】Guidクラスを使用するために追加
using System.Collections;
using System.Collections.Generic;
using System.Linq; // OrderBy（シャッフル）に使用
using System.Text;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// 【出題・判定管理クラス】
/// ランダム出題、ガイド表示、確定時の正誤判定、ミス演出を一括管理する
/// </summary>
public class MorseQuestionManager : MonoBehaviour
{
    // ==========================================
    // ■ 参照・コンポーネント
    // ==========================================
    [Header("References")]
    [SerializeField] private MorseInputHandler inputHandler;
    [SerializeField] private TextMeshProUGUI questionText;    
    [SerializeField] private TextMeshProUGUI guideText;       
    [SerializeField] private TextMeshProUGUI feedbackText; 
    [SerializeField] private Image backgroundPanel; 

    // ==========================================
    // ■ セッション設定（ランダム・ガイド）
    // ==========================================
    [Header("Game Session Settings")]
    [SerializeField] private string[] questionPool = { "アキ", "スカウト", "ソナエヨツネニ", "タカ", "ユウキ" };
    public int questionCount = 3; 
    public bool isGuideActive = true; 

    private List<string> currentSessionQuestions = new List<string>(); 
    private int currentQuestionIndex = 0;
    private string currentTargetWord;
    private bool isSuccess = false;
    private Color originalColor; 

    // ==========================================
    // ■ 初期化とイベント購読
    // ==========================================
    void Start()
    {
        if (backgroundPanel != null) originalColor = backgroundPanel.color;

        if (inputHandler != null)
        {
            // 打鍵開始で「ミス！」表示を消去
            inputHandler.OnInputStarted += ClearFeedback;
            // 文字確定の瞬間に判定を実行（Update監視より正確）
            inputHandler.OnCharacterConfirmed += CheckInput;
        }

        SetupSession();
    }

    private void ClearFeedback()
    {
        if (feedbackText != null && !isSuccess) feedbackText.text = "";
    }

    // ==========================================
    // ■ 出題・ガイドロジック
    // ==========================================
    public void SetupSession()
    {
        // プールをシャッフルして指定数だけ抽出
        currentSessionQuestions = questionPool
            .OrderBy(x => Guid.NewGuid()) 
            .Take(questionCount)
            .ToList();

        currentQuestionIndex = 0;
        StartNewQuestion();
    }

    public void StartNewQuestion()
    {
        if (currentQuestionIndex >= currentSessionQuestions.Count)
        {
            questionText.text = "全問終了！";
            guideText.text = "";
            feedbackText.text = "リザルトへ...";
            return;
        }

        isSuccess = false;
        currentTargetWord = currentSessionQuestions[currentQuestionIndex];
        questionText.text = currentTargetWord;
        
        GenerateGuideText();

        feedbackText.text = "";
        if (inputHandler != null)
        {
            inputHandler.ResetInput();
            inputHandler.IsInputLocked = false; 
        }
    }

    public void GenerateGuideText()
    {
        // Toggleの状態に応じて表示・非表示を切り替え
        if (!isGuideActive || MorseConverter.Instance == null)
        {
            guideText.text = "";
            return;
        }

        StringBuilder sb = new StringBuilder();
        foreach (char c in currentTargetWord)
        {
            string signal = MorseConverter.Instance.GetSignal(c.ToString());
            sb.Append(signal);
            sb.Append("  ");
        }
        guideText.text = sb.ToString().Trim();
    }

    // ==========================================
    // ■ 判定ロジック（イベント駆動）
    // ==========================================
    private void CheckInput()
    {
        if (isSuccess || inputHandler == null) return;

        string currentInput = inputHandler.FullInputString;
        int index = currentInput.Length - 1;

        // 1文字ごとの正誤判定（1文字目から確実に動作）
        if (index >= 0 && index < currentTargetWord.Length)
        {
            if (currentInput[index] != currentTargetWord[index])
            {
                OnMistake();
                return;
            }
        }

        // 全クリア判定
        if (currentInput == currentTargetWord)
        {
            StartCoroutine(HandleCorrectAnswer());
        }
    }

    // ==========================================
    // ■ 演出ロジック（フィードバック）
    // ==========================================
    private void OnMistake()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySE(SESoundType.Incorrect);
        feedbackText.text = "<color=red>ミス！リセットされました</color>";
        StartCoroutine(FlashBackground());

        if (inputHandler != null) inputHandler.ResetInput();
    }

    private IEnumerator FlashBackground()
    {
        if (backgroundPanel == null) yield break;
        backgroundPanel.color = Color.red;
        yield return new WaitForSeconds(0.30f);
        backgroundPanel.color = originalColor;
    }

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

    public void OnResetButtonClicked()
    {
        if (isSuccess) return; 
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        if (inputHandler != null) inputHandler.ResetInput();
    }
}