using UnityEngine;

[RequireComponent (typeof(CubeCollider),typeof(Rigidbody))]
public class CubeCollider : MonoBehaviour
{
    private void OnTriggerEnter(UnityEngine.Collider other)
    {
        Debug.Log(other.TryGetComponent(out CubePredictor lCu));
        if(other.TryGetComponent(out CubePredictor lC))
        {
            lC.AddAnimation(AnimationType.Lose, AnimationType.Lose, AnimationType.Lose);
            Destroy(lC.gameObject);
            GetComponent<CubePredictor>().AddAnimation(AnimationType.Lose, AnimationType.Lose, AnimationType.Lose, AnimationType.Lose);
            Destroy(gameObject);
        }
        Debug.Log(other.gameObject.name);
    }


}
