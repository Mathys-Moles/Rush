using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class JusiHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private float _HoverScale;
    [SerializeField] private float _RotationDegrees;
    [SerializeField] private float _Time;


    private Vector3 _InitScale;
    private Quaternion _InitRotation;
    private void Awake()
    {
        _InitScale = transform.localScale;
        _InitRotation = transform.rotation;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        OnPointerExit(eventData);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOScale(_InitScale * _HoverScale, _Time);
        transform.DORotateQuaternion(Quaternion.AngleAxis(transform.eulerAngles.z,transform.forward) * _InitRotation, _Time);

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(_InitScale, _Time);
        transform.DORotateQuaternion(_InitRotation, _Time);
    }
}
