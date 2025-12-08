using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    [SerializeField]private CanvasGroup[] _Manage;

    public void SetCanvas(CanvasGroup pCanvas)
    {
        foreach (CanvasGroup c in _Manage)
        {
            c.gameObject.SetActive(false);
        }
        pCanvas.gameObject.SetActive(true);
    }
}
