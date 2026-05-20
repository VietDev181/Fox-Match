using DG.Tweening;
using UnityEngine;

public class FXController : MonoBehaviour
{
    [SerializeField] private ParticleSystem correctVfx;
    [SerializeField] private ParticleSystem wrongVfx;
    [SerializeField] private Transform cameraShakeTarget;
    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeStrength = 0.4f;
    [SerializeField] private int shakeVibrato = 12;

    private IMathSessionService session;
    private Vector3 cameraOriginalPos;
    private Tween shakeTween;

    public void Initialize(IMathSessionService session)
    {
        this.session = session;
        if (cameraShakeTarget != null) cameraOriginalPos = cameraShakeTarget.localPosition;
        this.session.OnAnswerEvaluated += HandleAnswer;
    }

    private void HandleAnswer(bool correct, int chosen)
    {
        if (correct)
        {
            if (correctVfx != null) correctVfx.Play();
        }
        else
        {
            if (wrongVfx != null) wrongVfx.Play();
            ShakeCamera();
        }
    }

    private void ShakeCamera()
    {
        if (cameraShakeTarget == null) return;
        shakeTween?.Kill();
        cameraShakeTarget.localPosition = cameraOriginalPos;
        shakeTween = cameraShakeTarget
            .DOShakePosition(shakeDuration, shakeStrength, shakeVibrato, 90f, false, true)
            .OnComplete(() => cameraShakeTarget.localPosition = cameraOriginalPos);
    }

    private void OnDestroy()
    {
        if (session != null) session.OnAnswerEvaluated -= HandleAnswer;
    }
}
