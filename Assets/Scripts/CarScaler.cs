using UnityEngine;
using DG.Tweening;

public class CarScaler : MonoBehaviour
{
    public KeyCode keyboardScalingKey = KeyCode.E;
    public KeyCode gamepadScalingKey = KeyCode.JoystickButton2;

    public float smallScale = 1f;
    public float bigScale = 1.5f;
    public float tweenTime = 0.25f;
    public Ease ease = Ease.OutCubic;

    bool isAlreadyBig;
    Tween scaleTween;

    void Start()
    {
        transform.localScale = Vector3.one * smallScale;
    }

    void Update()
    {
        if (Input.GetKeyDown(keyboardScalingKey) || Input.GetKeyDown(gamepadScalingKey))
        {
            isAlreadyBig = !isAlreadyBig;

            scaleTween?.Kill();

            float target = isAlreadyBig ? bigScale : smallScale;
            scaleTween = transform.DOScale(Vector3.one * target, tweenTime).SetEase(ease);
        }
    }
}
