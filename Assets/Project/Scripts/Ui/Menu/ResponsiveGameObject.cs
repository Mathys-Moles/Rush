using UnityEngine;

[ExecuteInEditMode]
public class ResponsiveGameObject : MonoBehaviour
{
    private Renderer rend;
    private Vector3 baseSize;

    private void OnEnable()
    {
        rend = GetComponent<Renderer>();
        ResponsiveWordCanvas.DoChangeSize += Responsive;
        baseSize = rend.bounds.size;
        Debug.Log("change");
    }

    private void OnDisable()
    {
        ResponsiveWordCanvas.DoChangeSize -= Responsive;
    }

    private void Responsive(Vector2 canvasSize, Vector3 pCanvasCenter)
    {
        Vector3 newScale = transform.localScale;
        newScale.x = canvasSize.x / baseSize.x;
        newScale.y = canvasSize.y / baseSize.y;

        transform.localScale = newScale;
    }
}
