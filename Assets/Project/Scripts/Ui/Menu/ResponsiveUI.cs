using UnityEngine;
[RequireComponent (typeof(RectTransform))]
public class ResponsiveUI : MonoBehaviour
{
    [SerializeField] private float _MinWithContition;
    private Vector2 _InitAnchorMin;
    private Vector2 _InitAnchorMax;
    private Vector2 _InitOffsetMax;
    private Vector2 _InitOffsetMin;

    [SerializeField] private Vector2 newAnchorMin;
    [SerializeField] private Vector2 newAnchorMax;
    [SerializeField] private Vector2 newOffsetMax;
    [SerializeField] private Vector2 newOffsetMin;

    private RectTransform _RectTransform;
    private void Awake() => _RectTransform = GetComponent<RectTransform>();
    void OnEnable()
    {
        _InitAnchorMin = _RectTransform.anchorMin;
        _InitAnchorMax = _RectTransform.anchorMax;
        _InitOffsetMax = _RectTransform.offsetMax;
        _InitOffsetMin = _RectTransform.offsetMin;
        ResponsiveWordCanvas.DoChangeSize += OnSizeChanged;
    }

    void OnDisable() => ResponsiveWordCanvas.DoChangeSize -= OnSizeChanged;
    private void OnSizeChanged(Vector2 pCanvasSize,Vector3 pCanvasPos) => Responsive(pCanvasSize.x < _MinWithContition);
    private void Responsive(bool pState)
    {
        if (pState)SetPosition(newAnchorMin, newAnchorMax, newOffsetMin, newOffsetMax);
        else SetPosition(_InitAnchorMin, _InitAnchorMax, _InitOffsetMin, _InitOffsetMax);
    }
    private void SetPosition(Vector2 pAnchorMin, Vector2 pAnchorMax, Vector2 pOffsetMin, Vector2 pOffsetMax)
    {
        _RectTransform.anchorMin = pAnchorMin;
        _RectTransform.anchorMax = pAnchorMax;

        _RectTransform.offsetMin = pOffsetMin;
        _RectTransform.offsetMax = pOffsetMax;
    }
}
