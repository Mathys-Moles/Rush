using UnityEngine;

public class RotationFolow : MonoBehaviour
{
    [SerializeField] public Transform target = null;

    private void Update()
    {
        if (target == null) return;
        transform.rotation = Quaternion.LookRotation(target.position - transform.position);

    }
}
