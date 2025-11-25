using UnityEngine;
using System;
[ExecuteInEditMode]
public class ResponsiveWordCanvas : MonoBehaviour
{
    public static Action<Vector2, Vector2, Vector3> OnChangeSize;
    public static Action<float> OnChangeSizeWith;


    private RectTransform rectTransform;
    private Vector2 lastSize;

    private void Awake()
    {

        lastSize = rectTransform.rect.size;
    }
    private void Update()
    {
        rectTransform = GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(Screen.width, Screen.height);
    }
    void OnRectTransformDimensionsChange()
    {
        CheckSizeChange();
    }
    private void CheckSizeChange()
    {
        rectTransform = GetComponent<RectTransform>();
        OnChangeSize?.Invoke(rectTransform.rect.size, transform.localScale, transform.position);
        OnChangeSizeWith?.Invoke(rectTransform.rect.size.x * transform.localScale.x);
    }
}


