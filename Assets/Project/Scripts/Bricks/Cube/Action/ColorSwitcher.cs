using UnityEngine;

public class ColorSwitcher : MonoBehaviour , ISelectable
{
    private Renderer _Renderer;
    private Color initColor;
    private void Start()
    {
        _Renderer = GetComponent<Renderer>();
        initColor = _Renderer.material.color;
    }
    public void Select()
    {
        Destroy(gameObject);
    }

    public void UnSelect()
    {
        
    }

    public void OnHover()
    {
        //_Renderer.material.color = Color.red;
    }

    public void UnHover()
    {
        //Renderer.material.color = initColor;
    }
    private void OnDestroy()
    {
        UnHover();
    }
}
