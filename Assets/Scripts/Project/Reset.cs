using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reset : MonoBehaviour
{
    public event Action Do;
    private float reset = float.PositiveInfinity;

    public static Reset Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (OVRInput.Get(OVRInput.RawButton.Y, OVRInput.Controller.LTouch))
        {
            if (reset == float.PositiveInfinity)
                reset = Time.time + 5f;
        }
        else
        {
            reset = float.PositiveInfinity;
        }

        if (Time.time > reset)
        {
            Debug.Log("Resetting");
            Do?.Invoke();
            BodySynchronizer.Instance.transform.SetParent(transform);
            BodySynchronizer.Instance.transform.localPosition = Vector3.zero;
            reset = float.PositiveInfinity;
        }
    }
}
