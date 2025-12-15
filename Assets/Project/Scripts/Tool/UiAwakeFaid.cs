using System.Collections;
using UnityEngine;

public class UiAwakeFaid : MonoBehaviour
{
    private CanvasGroup m_Group;
    private float wheint = 1.5f;
    private void Awake()
    {
        m_Group = GetComponent<CanvasGroup>();
        StartCoroutine(FaidIn());
    }
    private IEnumerator FaidIn()
    {
        while(true)
        {
            wheint -= 0.1f;
            m_Group.alpha = wheint;
            if (wheint <= 0) break;
            yield return new WaitForSeconds(0.1f);
        }
        gameObject.SetActive(false);
        yield break;
    }
}
