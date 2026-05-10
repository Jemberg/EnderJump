using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using HCIKonstanz.Colibri.Synchronization;

[RequireComponent(typeof(SyncTransform))]

public class Floating : MonoBehaviour
{
    public bool Running;
    public float Amplitude = 1f;
    public float Speed = 1f;

    private float offset;
    private Vector3 start;


    private void Start()
    {
        offset = UnityEngine.Random.value * Mathf.PI * 2f;
        start = transform.localPosition;
        StartCoroutine(CheckPhysicsAuthohrity());
    }

    private void Update()
    {
        if (Running)
            transform.localPosition = start + Mathf.Sin(Time.time * Speed + offset) * Amplitude * Vector3.up;
    }

    private IEnumerator CheckPhysicsAuthohrity()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            var minID = SyncPlayer.players.Select(p => Guid.Parse(p.Id)).Min();
            Running = minID == Guid.Parse(BodySynchronizer.Instance.Player.Id);
        }
    }
}