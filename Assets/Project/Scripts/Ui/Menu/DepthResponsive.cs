using System;
using UnityEngine;
public class DepthResponsive : MonoBehaviour
{
    [SerializeField] private float _Influance = 5f;
    [SerializeField] private float _Ratio = 5f;
    [SerializeField] private float _DistanceMin;
    private Vector3 _InitPos;
    

    private void Awake() => _InitPos = transform.position;
    private void OnEnable() => ResponsiveWordCanvas.DoChangeSize += Responsive;
    private void OnDisable() => ResponsiveWordCanvas.DoChangeSize -= Responsive;

    private void Responsive(Vector2 pCanvasSize, Vector3 pCanvasPos)
    {
        float height = pCanvasSize.y;

        // direction vers le canvas
        Vector3 direction = (pCanvasPos - _InitPos).normalized;

        // distance brute
        float distance = height * _Influance;

        // nouvelle position
        transform.position = _InitPos + direction * distance;
    }


}
