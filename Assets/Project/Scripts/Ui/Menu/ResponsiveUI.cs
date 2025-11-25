using UnityEngine;
public class ResponsiveUI : MonoBehaviour
{
    [SerializeField] private float minWithContition;
    private Vector2 initAnchorMin;
    private Vector2 initAnchorMax;
    private Vector2 initOffsetMax;
    private Vector2 initOffsetMin;

    [SerializeField] private Vector2 newAnchorMin;
    [SerializeField] private Vector2 newAnchorMax;
    [SerializeField] private Vector2 newOffsetMax;
    [SerializeField] private Vector2 newOffsetMin;

    private RectTransform rect;

    void OnEnable()
    {
        rect = GetComponent<RectTransform>();
        if (rect == null)
        {
            Debug.LogError($"ResponsiveUI requires a RectTransform on {gameObject.name}");
            return;
        }

        // sauvegardes initiales
        initAnchorMin = rect.anchorMin;
        initAnchorMax = rect.anchorMax;
        initOffsetMax = rect.offsetMax;
        initOffsetMin = rect.offsetMin;

        ResponsiveWordCanvas.OnChangeSizeWith += OnSizeWidthChanged;
    }

    void OnDisable()
    {
        ResponsiveWordCanvas.OnChangeSizeWith -= OnSizeWidthChanged;
    }

    private void OnSizeWidthChanged(float pWidth)
    {
        Debug.Log($"OnSizeWidthChanged: {pWidth} (threshold {minWithContition})  {(pWidth < minWithContition)}");
        Responsive(pWidth < minWithContition);
    }

    private void Responsive(bool pState)
    {
        if (rect == null) return;

        if (pState)
            SetPosition(newAnchorMin, newAnchorMax, newOffsetMin, newOffsetMax);
        else
            SetPosition(initAnchorMin, initAnchorMax, initOffsetMin, initOffsetMax);
    }

    // Note : on passe d'abord anchors (pour garder le référentiel), puis offsets
    private void SetPosition(Vector2 pAnchorMin, Vector2 pAnchorMax, Vector2 pOffsetMin, Vector2 pOffsetMax)
    {
        // guards
        if (rect == null) return;

        rect.anchorMin = pAnchorMin;
        rect.anchorMax = pAnchorMax;

        // appliquer offsets après anchors
        rect.offsetMin = pOffsetMin;
        rect.offsetMax = pOffsetMax;

        // utile pour forcer recalcul dans certains cas (layout groups)
        // UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
    }

    // méthode publique de test (à appeler depuis l'inspecteur via un autre script ou bouton)
    public void TestToggle()
    {
        Responsive(true);
        Debug.Log("Responsive: applied small layout");
    }
}
