using System;
using UnityEngine;
using UnityEngine.UI;

public class LaneInput : MonoBehaviour
{
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    [SerializeField] private bool enableKeyboard = true;
    [SerializeField] private float keyRepeatBlockTime = 0.05f;

    public event Action OnMoveLeft;
    public event Action OnMoveRight;

    private float lastKeyTime;

    private void Awake()
    {
        if (leftButton != null) leftButton.onClick.AddListener(FireLeft);
        if (rightButton != null) rightButton.onClick.AddListener(FireRight);
    }

    private void OnDestroy()
    {
        if (leftButton != null) leftButton.onClick.RemoveListener(FireLeft);
        if (rightButton != null) rightButton.onClick.RemoveListener(FireRight);
    }

    private void Update()
    {
        if (!enableKeyboard) return;
        if (Time.unscaledTime - lastKeyTime < keyRepeatBlockTime) return;

        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            lastKeyTime = Time.unscaledTime;
            FireLeft();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            lastKeyTime = Time.unscaledTime;
            FireRight();
        }
    }

    private void FireLeft() => OnMoveLeft?.Invoke();
    private void FireRight() => OnMoveRight?.Invoke();
}
