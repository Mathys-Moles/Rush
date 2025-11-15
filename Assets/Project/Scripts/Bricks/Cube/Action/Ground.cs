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
        _Renderer.material.color = Color.blue;
    }

    public void UnSelect()
    {
        _Renderer.material.color = Color.white;
    }
}
