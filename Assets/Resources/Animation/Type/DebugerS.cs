using System;
using UnityEngine;
using UnityEngine.UIElements;

public class DebugerS : MonoBehaviour
{
    public void Play()
    {
        GetComponent<Animation>().Play();
    }
}
