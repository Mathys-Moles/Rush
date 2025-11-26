using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static Action OnReset;
    public void DoReset() => OnReset?.Invoke();
}
