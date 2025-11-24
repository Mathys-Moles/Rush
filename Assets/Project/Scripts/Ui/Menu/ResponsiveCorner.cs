using UnityEngine;
[ExecuteInEditMode]
public class ResponsiveCorner : MonoBehaviour
{
    [SerializeField] Vector2 positon;
    [SerializeField] float depth;
    private void OnEnable() => ResponsiveWordCanvas.OnChangeSize += Responsive;

    private void OnDisable() => ResponsiveWordCanvas.OnChangeSize -= Responsive;
 

    private void Responsive(Vector2 pCanvasSize,Vector2 pCanvasScale, Vector3 pCanvasCenter)
    {
        pCanvasSize *= 0.5f;
        float lX = pCanvasSize.x * positon.x * pCanvasScale.x;
        float lY = pCanvasSize.y * positon.y * pCanvasScale.x;
        transform.position = pCanvasCenter + new Vector3(lX, lY, depth);
    }
}
