using UnityEngine;

public class TickFeedBack : MonoBehaviour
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
      //  transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, pTime);
    }
}
