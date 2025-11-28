using UnityEngine;

public class Playable : MonoBehaviour
{
    protected bool m_Run = false;
    public void Play() { m_Run = true; }
    public void Pause() { m_Run = false; }
    public void Switch() 
    {
        m_Run = !m_Run;
    }
}
