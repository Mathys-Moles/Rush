using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonLightColorHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler , IPointerClickHandler
{
    [SerializeField] private Light[] _Lights;
    [SerializeField] private float _Time;
    [SerializeField] private Color _NewColor;
    [SerializeField] private bool clickExit = true;

    private Color _InitColor;

    private void Awake()
    {
        _InitColor = _Lights[0].color;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_Lights == null) return;
        foreach (Light lLight in _Lights)
        {
            lLight.DOColor(_NewColor, _Time);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_Lights == null) return;
        foreach (Light lLight in _Lights)
        {
            lLight.DOColor(_InitColor, _Time);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
       if(clickExit) OnPointerExit(eventData);

    }


}
