using UnityEngine;

public class TickFeedBack : MonoBehaviour
{
    TickManager tickManager;
    Renderer rend;
    private void Start()
    {
        rend = GetComponent<Renderer>();
        tickManager = TickManager.GetInstance();
        tickManager.DoTickRatio += OnTickRatio;
        tickManager.DoTick += OnTick;
    }
    private void OnTick()
    {
    }
    private void OnTickRatio(float pTime)
    {
        rend.material.color = Color.Lerp(Color.red,Color.white, pTime);
    }
}
