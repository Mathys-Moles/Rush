using UnityEngine;
public class TickFeedBack : MonoBehaviour
{
    [SerializeField] private float _ScaleFeedBack;
    [SerializeField] private AnimationCurve _Curve;
    private Vector3 _InitScale;
    private void Awake() => _InitScale = transform.localScale;
    private void Start() => TickManager.GetInstance().DoTickRatio += OnTickRatio;
    private void OnTickRatio(float pTime) => transform.localScale = Vector3.LerpUnclamped(_InitScale, _InitScale * _ScaleFeedBack, _Curve.Evaluate(pTime));
}
