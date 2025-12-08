using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static Action OnReset;
    public static Action OnExit;

    public void DoReset() => OnReset?.Invoke();
    public void DoExit() => OnExit?.Invoke();

}
