using UnityEngine;
using UnityEngine.EventSystems;

public class SoundButton : MonoBehaviour
{
    [SerializeField]private AudioSource hover;
    [SerializeField] private AudioSource pressed;
    public void OnPointerEnter(PointerEventData eventData)
    {
        hover.Play();
        Debug.Log("Hover");
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        pressed.Play();
        Debug.Log("Press");

    }
}
