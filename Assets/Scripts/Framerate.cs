using UnityEngine;

public class Framerate : MonoBehaviour
{
    public int FramesPerSecond = 120;

    void Start()
    {
        OVRPlugin.systemDisplayFrequency = FramesPerSecond;
    }
}
