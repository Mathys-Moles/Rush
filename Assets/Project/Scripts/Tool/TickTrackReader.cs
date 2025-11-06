using System.Collections.Generic;
using UnityEngine;

public class TickTrackReader : MonoBehaviour
{
    [SerializeField] private AudioClip _AudioClip;
    [SerializeField] private AudioSource _AudioSource;
    [SerializeField] private float _Threshold = 0.2f;
    [SerializeField] private float _MinInterval = 0.05f;
    [SerializeField] private float _Di = 0.05f;


    private List<float> _TickTimes = new List<float>();

    public float[] ticks;
    void Awake()
    {
        DetectTicks(_AudioClip);
    }

    void DetectTicks(AudioClip pClip)
    {
        if (pClip == null)
            return;

        float[] lSamples = new float[pClip.samples * pClip.channels];
        pClip.GetData(lSamples, 0);

        float lLastTickTime = -_MinInterval;
        float lSampleRate = pClip.frequency;

        _TickTimes.Clear();
        
        for (int i = 0; i < lSamples.Length; i += pClip.channels)
        {
            float lAmplitude = 0f;
            for (int c = 0; c < pClip.channels; c++)
                lAmplitude += Mathf.Abs(lSamples[i + c]);
            lAmplitude /= pClip.channels;

            if (lAmplitude > _Threshold)
            {
                float lTime = i / (float)(lSampleRate * pClip.channels);

                if (lTime - lLastTickTime >= _MinInterval)
                {
                    lLastTickTime = lTime;
                    _TickTimes.Add(lTime);
                }
            }
        }

        ticks = new float[_TickTimes.Count + 1];
        ticks[0] = _TickTimes[0] + 0.08f;
        for (int i = 1; i < _TickTimes.Count; i++)
        {
            float lDelta = _TickTimes[i] - _TickTimes[i - 1];
            ticks[i] = lDelta;
        }
        _AudioSource.Play();
    }
}
