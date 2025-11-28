using UnityEngine;
using UnityEngine.UI;

[RequireComponent (typeof(Slider))]
public class SliderValue : MonoBehaviour
{
    [SerializeField]private TickManager _TickManager;
    private void Awake() => GetComponent<Slider>().onValueChanged.AddListener(_TickManager.SetDurationTick);
}
