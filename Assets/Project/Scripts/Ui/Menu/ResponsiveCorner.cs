using UnityEngine;
[ExecuteInEditMode]
public class ResponsiveCorner : MonoBehaviour
{
    [SerializeField]private Vector2 positon;
    [SerializeField]private float depth;
    private void OnEnable() => ResponsiveWordCanvas.DoChangeSize += Responsive;
    private void OnDisable() => ResponsiveWordCanvas.DoChangeSize -= Responsive;
    private void Responsive(Vector2 pCanvasSize, Vector3 pCanvasCenter)
    {
        pCanvasSize *= 0.5f;
        float lX = pCanvasSize.x * positon.x;
        float lY = pCanvasSize.y * positon.y;
        transform.position = pCanvasCenter + new Vector3(lX, lY, depth);
    }
}
