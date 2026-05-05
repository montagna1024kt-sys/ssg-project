using UnityEngine;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// 【出題・判定・計測管理クラス：統計表示＆ポーズ対応版】
/// リアルタイムの統計表示と、設定画面表示時のタイマー一時停止を制御する
/// </summary>
public class MorseQuestionManager : MonoBehaviour
{
    // ==========================================
    // ■ 参照項目（追加分）
    // ==========================================

    [Header("Countdown UI")]
    [SerializeField] private TextMeshProUGUI countdownText; // 画面中央の大きな数字用


    [Header("Stats UI")]
    [SerializeField] private TextMeshProUGUI elapsedTimeText; // プレイ中の経過時間表示用
    [SerializeField] private TextMeshProUGUI currentMissText;  // プレイ中のミス回数表示用
    [SerializeField] private ResultManager resultManager;
    [SerializeField] private MorseInputHandler inputHandler;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI questionText;    
    [SerializeField] private TextMeshProUGUI guideText;       
    [SerializeField] private TextMeshProUGUI feedbackText; 
    [SerializeField] private Image backgroundPanel;

    [SerializeField] private TextMeshProUGUI inputText; //モールス文字表示用

    [Header("Settings")]
    public bool ShowGuide = true;

// ==========================================
    // ■ 出題リスト（カテゴリ別）
    // ==========================================
    [Header("Question Data")]
    [SerializeField] private string[] practiceAlphabet = { "ア", "イ", "ウ", "エ", "オ", "カ", "キ", "ク", "ケ", "コ","サ","シ","ス", "セ", "ソ", "タ", "チ", "ツ", "テ", "ト", "ナ", "ニ", "ヌ", "ネ", "ノ", "ハ", "ヒ", "フ", "ヘ", "ホ", "マ", "ミ", "ム", "メ", "モ", "ヤ", "ユ", "ヨ", "ワ", "ヰ",  "ヱ", "ヲ", "゛", "゜" }; // 50音
    [SerializeField] private string[] introWords = { "アキ", "ウミ", "タカ", "イヌ" };
    [SerializeField] private string[] advancedWords = { "スカウト", "ソナエヨ", "ホンノウ", "ミライ" };
    [SerializeField] private string[] demonWords = { "ソナエヨツネニ", "モールスシンゴウ", "デンパトウ","ロープワーク" };


    private GameMode selectedMode;
    private Difficulty selectedDifficulty;
    public int questionCount = 3; 
    //public bool isGuideActive = true; 

    // ==========================================
    // ■ 内部変数・計測データ
    // ==========================================
    private List<string> currentSessionQuestions = new List<string>(); 
    private int currentQuestionIndex = 0;
    private string currentTargetWord;
    private bool isSuccess = false;
    private Color originalColor; 

    private float accumulatedTime; // 過去の計測合計
    private float lastResumeTime;  // 最後に再開した時刻
    private bool isTimerPaused = true; 
    
    private int totalMissCount;
    private int totalCharCount;

    private string currentQuestionText;

    // ==========================================
    // ■ タイマー制御メソッド
    // ==========================================
    public void PauseTimer()
    {
        if (isTimerPaused) return;
        // 現在までの経過時間を累積に加算して停止
        accumulatedTime += Time.time - lastResumeTime;
        isTimerPaused = true;
        
        // 設定中は入力もロックする
        if (inputHandler != null) inputHandler.IsInputLocked = true;
    }

    public void ResumeTimer()
    {
        if (!isTimerPaused) return;
        // 再開時刻を記録
        lastResumeTime = Time.time;
        isTimerPaused = false;
        
        // 入力ロックを解除（ただし問題クリア後などは除く）
        if (inputHandler != null && !isSuccess) inputHandler.IsInputLocked = false;
    }

    private float GetCurrentElapsedTime()
    {
        if (isTimerPaused) return accumulatedTime;
        return accumulatedTime + (Time.time - lastResumeTime);
    }

    // ==========================================
    // ■ セッション管理
    // ==========================================
    void Start()
    {
        //Debug.Log(practiceAlphabet.Length);
        if (backgroundPanel != null) originalColor = backgroundPanel.color;
        if (inputHandler != null)
        {
            inputHandler.OnInputStarted += ClearFeedback;
            inputHandler.OnCharacterConfirmed += CheckInput;
        }
    }

    public void SetSessionSettings(GameMode mode, Difficulty diff)
    {
        selectedMode = mode;
        selectedDifficulty = diff;
    }

    public void SetupSession()
    {
        //Debug.Log("setupSession");

        //0.初期化処理
        //Debug.Log("bef"+accumulatedTime);
        accumulatedTime = 0.0f;
        //Debug.Log("aft"+accumulatedTime);
        inputText.text="";
        PauseTimer();
        //inputHandler.ResetInput();
        

        
// 1. 準備（タイマーは停止状態）
// 1. モードに応じてプールを選択
        string[] pool = practiceAlphabet;
        if (selectedMode == GameMode.Practical)
        {
            switch (selectedDifficulty)
            {
                case Difficulty.Intro: pool = introWords; break;
                case Difficulty.Advanced: pool = advancedWords; break;
                case Difficulty.Demon: pool = demonWords; break;
            }
        }

        // 2. シャッフルして抽出
        currentSessionQuestions = pool.OrderBy(x => Guid.NewGuid()).Take(questionCount).ToList();
        
        // --- 修正：濁点・半濁点をバラバラにする処理 ---
        for (int i = 0; i < currentSessionQuestions.Count; i++)
        {
            currentSessionQuestions[i] = NormalizeJapanese(currentSessionQuestions[i]);
        }

        currentQuestionIndex = 0;
        totalMissCount = 0;
        totalCharCount = currentSessionQuestions.Sum(s => s.Length);

        // 2. UIを一時非表示にする
        questionText.text = "";
        guideText.text = "";
        if (elapsedTimeText != null) elapsedTimeText.text = "TIME: 0s";
        if (currentMissText != null) currentMissText.text = "MISS: 0";
        if (inputHandler != null) inputHandler.IsInputLocked = true;

        // 3. カウントダウン開始
        StopAllCoroutines();
        StartCoroutine(CountdownCoroutine());
    }

    private IEnumerator CountdownCoroutine()
    {
        if (countdownText != null) countdownText.gameObject.SetActive(true);

        // --- ここで GameStart SE を鳴らす！ ---
        if (countdownText != null) countdownText.text = "START!";
        
        if (AudioManager.Instance != null)
        {
            // 先ほど設定した GameStart 用の列挙型を指定
            AudioManager.Instance.PlaySE(SESoundType.GameStart);
        }
        // ------------------------------------

        for (int i = 3; i > 0; i--)
        {
            if (countdownText != null) countdownText.text = i.ToString();
            // ここで「ピッ」という短いSEを鳴らしても良いでしょう
            yield return new WaitForSeconds(1.0f);
        }

        if (countdownText != null) countdownText.text = "START!";

        
        yield return new WaitForSeconds(0.5f);
        
        if (countdownText != null) countdownText.gameObject.SetActive(false);

        // 念入りにここでもロック解除を呼ぶ
        if (inputHandler != null) 
        {
            inputHandler.ResetInput(); // 溜まった入力をクリア
            inputHandler.IsInputLocked = false; 
        }

        // 4. ゲーム開始
        accumulatedTime = 0;
        lastResumeTime = Time.time;
        isTimerPaused = false;
        
        StartNewQuestion();
    }
    
    void Update()
    {
        // 統計情報のリアルタイム更新
        if (!isTimerPaused && !isSuccess)
        {
            float currentTime = GetCurrentElapsedTime();
            // Mathf.FloorToInt をやめて、F1 (小数点第1位) で表示
            if (elapsedTimeText != null) 
                elapsedTimeText.text = $"TIME: {currentTime:F1}s";
            
            if (currentMissText != null) 
                currentMissText.text = $"MISS: {totalMissCount}";
        }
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
        currentQuestionText = currentSessionQuestions[currentQuestionIndex];
        currentTargetWord = currentSessionQuestions[currentQuestionIndex];
        questionText.text = currentTargetWord;
        //Debug.Log("currentQtext"+currentQuestionText);
        //Debug.Log("currentTword"+currentTargetWord);


        string guide = GenerateGuideText(currentQuestionText);
        
        if (guideText != null)
            {
                guideText.gameObject.SetActive(ShowGuide);
                if (ShowGuide)
                {
                    guideText.text = GenerateGuideText(currentQuestionText);
                }
            }
            
        GenerateGuideText(currentQuestionText);

        feedbackText.text = "";
        if (inputHandler != null)
        {
            inputHandler.ResetInput();
            inputHandler.IsInputLocked = false; 
        }
    }

/// <summary>
/// 受け取った文字列をモールス符号のガイド表示に変換する
/// </summary>
private string GenerateGuideText(string text)
{
    if (string.IsNullOrEmpty(text)) return "";

    System.Text.StringBuilder sb = new System.Text.StringBuilder();
    
    foreach (char c in text)
    {
        // MorseConverterを使って1文字ずつ符号を取得
        string signal = MorseConverter.Instance.GetSignal(c.ToString());
        
        if (!string.IsNullOrEmpty(signal))
        {
            sb.Append(signal);
        }
        
        // 文字の区切りとしてスペースを入れる
        sb.Append("  "); 
    }

    return sb.ToString().Trim();
}
    /// <summary>
    /// 日本語の「ガ」などを「カ」「゛」の2文字に分解する
    /// </summary>
    private string NormalizeJapanese(string text)
    {
        // .NETの正規化を利用して「ガ」を「カ+結合用濁点」に分解
        string normalized = text.Normalize(NormalizationForm.FormD);
        
        // 結合用濁点を、モールス辞書の「゛」「゜」に置換
        StringBuilder sb = new StringBuilder();
        foreach (char c in normalized)
        {
            if (c == '\u3099') sb.Append("゛");      // 結合濁点
            else if (c == '\u309A') sb.Append("゜"); // 結合半濁点
            else sb.Append(c);
        }
        return sb.ToString();
    }

    // ==========================================
    // ■ フィードバック制御
    // ==========================================
    /// <summary>
    /// 新しい入力が始まったら「ミス！」などの表示を消す
    /// </summary>
    private void ClearFeedback()
    {
        // まだ正解していない（isSuccess = false）場合のみ、表示をクリアする
        if (feedbackText != null && !isSuccess)
        {
            feedbackText.text = "";
        }
    }

    // ==========================================
    // ■ 判定ロジック（イベント駆動）
    // ==========================================
    private void CheckInput()
    {
        if (isSuccess || inputHandler == null) return;

        string currentInput = inputHandler.FullInputString;
        int index = currentInput.Length - 1;

        //Debug.Log(currentInput);
        // 1文字ごとの正誤判定（1文字目から確実に動作）
        if (index >= 0 && index < currentTargetWord.Length)
        {
            //Debug.Log("index:"+index);
            //Debug.Log("currentTword Length"+currentTargetWord.Length);
            if (currentInput[index] != currentTargetWord[index])
            {
                Debug.Log("mistake()");
                OnMistake();
                return;
            }

        }
        else
        {
            OnMistake();
            return;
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
        totalMissCount++; // ミス回数を加算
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
        // --- 修正箇所：最後の問題かどうかを判定し、即座にタイマーを止める ---
        bool isLastQuestion = currentQuestionIndex + 1 >= currentSessionQuestions.Count;
        if (isLastQuestion)
        {
            PauseTimer(); // 演出待ちの前に時計をロック！
        }
        // -------------------------------------------------------------

        feedbackText.text = "<color=yellow>正解！</color>";
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySE(SESoundType.Correct);

        yield return new WaitForSeconds(1.0f); // この1秒間はもう計測されません

        currentQuestionIndex++;
        
        if (isLastQuestion)
        {
            FinishGame();
        }
        else
        {
            StartNewQuestion();
        }
    }


    private void FinishGame()
    {
        PauseTimer(); // 終了時にタイマー停止
        float finalTime = GetCurrentElapsedTime();
        
        GameResultData results = new GameResultData
        {
            ClearTime = finalTime,
            MissCount = totalMissCount,
            TotalQuestions = questionCount,
            TotalChars = totalCharCount
        };

        // UIを切り替えて結果を表示
        if (UIManager.Instance != null) UIManager.Instance.ShowPanel(GameState.Result);
        if (resultManager != null) resultManager.ShowResult(results);
    }
    public void OnResetButtonClicked()
    {
        if (isSuccess) return; 
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        if (inputHandler != null) inputHandler.ResetInput();
    }
}