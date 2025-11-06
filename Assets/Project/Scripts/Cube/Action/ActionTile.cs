using UnityEngine;

public abstract class ActionTile : MonoBehaviour
{
    public void Awake(){gameObject.tag = "ActionTile";}
    public abstract void SetAction(Cube pCube);
}
