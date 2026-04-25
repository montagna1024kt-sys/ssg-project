using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MorseLightController : MonoBehaviour
{
    [SerializeField] private Image lightImage; // 光らせるUIイメージ
    [SerializeField] private Color onColor = Color.yellow;
    [SerializeField] private Color offColor = new Color(0.2f, 0.2f, 0, 1f); // 暗い黄色

    void Start()
    {
        SetLight(false);
    }

    public void SetLight(bool isOn)
    {
        if (lightImage != null)
        {
            lightImage.color = isOn ? onColor : offColor;
        }
    }
}
