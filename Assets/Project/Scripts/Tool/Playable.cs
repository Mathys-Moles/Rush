using UnityEngine;

public class Playable : MonoBehaviour
{
    protected virtual void Start()
    {

    }
    protected bool m_Run = false;
    public void Play() { m_Run = true; }
    public void Pause() { m_Run = false; }

  //public bool Switch()
  //{
  //    m_Run = !m_Run;
  //    return m_Run;
  //}
    public void Switch()
    {
        m_Run = !m_Run;
    }
}
