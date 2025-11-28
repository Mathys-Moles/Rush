using UnityEngine;
using System;
public class ResponsiveWordCanvas : MonoBehaviour
{
    public static Action<Vector2, Vector3> DoChangeSize;
    private RectTransform _RectTransform;

    private void Awake() => _RectTransform = GetComponent<RectTransform>();
    //private void Update() => _RectTransform.sizeDelta = new Vector2(Screen.width, Screen.height);
    void OnRectTransformDimensionsChange() => CheckSizeChange();
    private void CheckSizeChange()
    {
        DoChangeSize?.Invoke(_RectTransform.rect.size * transform.localScale, transform.position);
    }
}


