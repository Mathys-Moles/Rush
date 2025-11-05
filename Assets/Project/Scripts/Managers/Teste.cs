using UnityEngine;

public class Teste : MonoBehaviour
{
    TickManager tickManager;
    Renderer rend;
    
    private void Start()
    {
        rend = GetComponent<Renderer>();
        tickManager = TickManager.GetInstance();
        tickManager.DoTickRatio += OnTick;
    }
    private void OnTick(float pTime)
    {
        rend.material.color = Color.Lerp(Color.red,Color.white, pTime);
    }
}
