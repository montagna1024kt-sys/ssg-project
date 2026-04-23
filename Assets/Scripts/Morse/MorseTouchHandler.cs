using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 【タッチ入力中継クラス：演出付き】
/// タッチした時だけ、対象のImageの色を変更してフィードバックを出す
/// </summary>
public class MorseTouchHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private MorseInputHandler inputHandler;
    [SerializeField] private Image targetImage; // 色を変えたいImage

    [Header("Color Settings")]
    [SerializeField] private Color pressedColor = new Color(0, 0, 0, 0.2f); // 押した時の色（例：少し暗い黒）
    
    private Color originalColor; // 元の色を保存

    void Start()
    {
        // もしImageがセットされていなければ、自身のImageを取得
        if (targetImage == null) targetImage = GetComponent<Image>();
        
        if (targetImage != null)
        {
            originalColor = targetImage.color;
        }
    }

    // 指が触れた瞬間
    public void OnPointerDown(PointerEventData eventData)
    {
        if (inputHandler != null)
        {
            inputHandler.StartPress();
        }

        // タッチ演出：色を「押した時の色」に変更
        if (targetImage != null)
        {
            targetImage.color = pressedColor;
        }
    }

    // 指を離した瞬間
    public void OnPointerUp(PointerEventData eventData)
    {
        if (inputHandler != null)
        {
            inputHandler.EndPress();
        }

        // 演出終了：元の色に戻す
        if (targetImage != null)
        {
            targetImage.color = originalColor;
        }
    }
}