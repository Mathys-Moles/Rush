using UnityEngine;
public class LightTick : MonoBehaviour
{
    [SerializeField] private float _MaxScale;
    private float _InitScale;
    private Light _Light;
    void Awake()
    {
        
        _Light = GetComponent<Light>();
        TickManager.DoTickRatio += OnRatio;
        TickManager.DoTick += OnRatio;

        _InitScale = _Light.spotAngle;
    }
    private void OnRatio()
    {
        float memo = _InitScale;
        _InitScale = _MaxScale;
        _MaxScale = memo;
    }
    private void OnRatio(float ratio)
    {
        _Light.spotAngle = Mathf.Lerp(_InitScale, _MaxScale, ratio);
    }
}
