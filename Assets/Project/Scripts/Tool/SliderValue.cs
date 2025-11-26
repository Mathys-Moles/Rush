using UnityEngine;
using UnityEngine.UI;

[RequireComponent (typeof(Slider))]
public class SliderValue : MonoBehaviour
{
    private Slider _Slider;
    [SerializeField]private TickManager _TickManager;
    private void Awake()
    {
        _Slider = GetComponent<Slider>();
    }
    public void OnChangeValue() => _TickManager.SetDurationTick(_Slider.value);
   
}
