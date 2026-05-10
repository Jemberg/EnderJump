using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HCIKonstanz.Colibri.Synchronization;

[RequireComponent(typeof(Collider))]
public class TeleportationAnchor : SyncBehaviour<TeleportationAnchor>
{
    [Sync]
    public bool Hold
    {
        get => hold;
        set
        {
            if (value)
            {
                if (!hold)
                {
                    timeout = Timeout();
                    StartCoroutine(timeout);
                }
            }
            else if (timeout != null)
            {
                
                StopCoroutine(timeout);
                timeout = null;
            }
            hold = value;
        }
    }

    private bool hold;

    public Transform Anchor;
    private Collider col;
    private IEnumerator timeout;

    private static List<TeleportationAnchor> anchors = new();

    private IEnumerator Timeout()
    {
        yield return new WaitForSeconds(5);
        Hold = false;
    }

    private void Start()
    {
        anchors.Add(this);
        col = GetComponent<Collider>();
    }

    public float AvoidHit(Vector3 start, Vector3 velocity)
    {
        var a = Physics.gravity.y;
        var v = velocity.y;
        var ys = start.y;
        var yt = col.bounds.max.y;
        var t = (-v - Mathf.Sqrt(v * v - 2 * a * (ys - yt))) / a;
        var pos = velocity * t + 0.5f * a * Vector3.down * t * t + start;
        var pos2 = new Vector3(pos.x, yt, pos.z);
        if (Vector3.Distance(col.ClosestPoint(pos2), pos2) < 0.1f)
        {
            var from = transform.parent.position;
            var to = from + (from - new Vector3(pos2.x, from.y, pos2.z)).normalized * 10f;
            if (!hold)
            {
                StartCoroutine(Evade(t, from, to));
                return 0f;
            }
            else
            {
                return t;
            }
        }
        return 0f;
    }

    public static float CheckAllHits(Vector3 start, Vector3 velocity)
    {
        float hitTime = 0f;
        foreach (var anchor in anchors)
        {
            hitTime += anchor.AvoidHit(start, velocity);
        }
        return hitTime;
    }

    private IEnumerator Evade(float time, Vector3 from, Vector3 to)
    {
        var progress = 0f;
        while (progress < time)
        {
            progress += Time.deltaTime;
            transform.parent.position = Vector3.Lerp(from, to, progress / time);
            yield return new WaitForEndOfFrame();
        }
        while (progress > 0)
        {
            progress -= Time.deltaTime;
            transform.parent.position = Vector3.Lerp(from, to, progress / time);
            yield return new WaitForEndOfFrame();
        }
    }
}
