using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Gate : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI answerLabel;
    [SerializeField] private Renderer frameRenderer;
    [SerializeField] private Color correctColor = new Color(0.2f, 1f, 0.4f);
    [SerializeField] private Color wrongColor = new Color(1f, 0.3f, 0.3f);

    public int AnswerValue { get; private set; }
    public event Action<Gate> OnPlayerEntered;

    private bool consumed;

    public void Setup(int value)
    {
        AnswerValue = value;
        consumed = false;
        if (answerLabel != null) answerLabel.text = value.ToString();
    }

    public void RevealResult(bool isCorrect)
    {
        if (frameRenderer == null) return;
        frameRenderer.material.color = isCorrect ? correctColor : wrongColor;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (consumed) return;
        if (!other.CompareTag("Player")) return;
        consumed = true;
        OnPlayerEntered?.Invoke(this);
    }
}
