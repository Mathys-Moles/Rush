using UnityEngine;

public class TickColorFeedBack : TickListener
{
    [SerializeField] private float _ScaleFeedBack;
    [SerializeField] private AnimationCurve _Curve;
    private Vector3 _InitScale;
    private void Awake() => _InitScale = transform.localScale;
    private void Start() => TickManager.DoTickRatio += OnTickRatio;
    protected override void OnTickRatio(float pTime) => GetComponentInChildren<Renderer>().material.color = Color.Lerp(Color.white, Color.red, pTime);
}
