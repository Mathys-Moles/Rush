
using UnityEngine;
public class TickFeedBack : TickListener 
{
    [SerializeField] private float _ScaleFeedBack;
    [SerializeField] private AnimationCurve _Curve;
    private Vector3 _InitScale;
    private void Awake() => _InitScale = transform.localScale;
    private void Start() => TickManager.DoTickRatio += OnTickRatio;
    protected override void OnTickRatio(float pTime) => transform.localScale = Vector3.LerpUnclamped(_InitScale, _InitScale * _ScaleFeedBack, _Curve.Evaluate(pTime));
}
