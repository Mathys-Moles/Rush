using UnityEngine;

public class Ground : MonoBehaviour, ISelectable
{
    private Renderer _Renderer;

    private void Start()
    {
        _Renderer = GetComponent<Renderer>();
    }
    public void Select()
    {
       
    }

    public void UnSelect()
    {
        
    }

    public void OnHover()
    {
        _Renderer.material.color = Color.blue;
    }

    public void UnHover()
    {
        _Renderer.material.color = Color.white;
    }
}
