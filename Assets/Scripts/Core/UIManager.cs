using UnityEngine;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject topPanel;
    [SerializeField] private GameObject modeSelectPanel;
    [SerializeField] private GameObject morsePlayPanel;
    [SerializeField] private GameObject resultPanel;

    [Header("Mobile Support")]
    [SerializeField] private GameObject mobileInputButton;

    private GameObject currentPanel;

    void Start()
    {
        // 初期状態はTOP画面
        InitializeUI();
        ShowPanel(GameState.Top);

        // スマホ判定：モバイルプラットフォームなら専用ボタンを有効化
        CheckDevice();
    }

    private void InitializeUI()
    {
        topPanel.SetActive(false);
        modeSelectPanel.SetActive(false);
        morsePlayPanel.SetActive(false);
        resultPanel.SetActive(false);
    }

    public void ShowPanel(GameState state)
    {
        InitializeUI(); // 全て隠す

        switch (state)
        {
            case GameState.Top:
                topPanel.SetActive(true);
                break;
            case GameState.ModeSelect:
                modeSelectPanel.SetActive(true);
                break;
            case GameState.MorsePlay:
                morsePlayPanel.SetActive(true);
                break;
            case GameState.Result:
                resultPanel.SetActive(true);
                break;
        }
    }

    private void CheckDevice()
    {
        // WebGLでもスマホブラウザならtrueを返す
        bool isMobile = Application.isMobilePlatform;
        mobileInputButton.SetActive(isMobile);
    }
}