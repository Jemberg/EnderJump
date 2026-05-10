using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TheForce : MonoBehaviour
{
    public float UseTime = 4f;
    public Transform Hand;
    public Transform IslandFX;
    public bool Casting { get; set; }

    private TeleportationAnchor[] teleportationAnchors;
    private bool missed;
    private float timeout = float.PositiveInfinity;

    private void Update()
    {
        if (!BodySynchronizer.Instance.HandFX)
            return;

        if (Casting && Time.time > timeout)
        {
            ResetVisuals();
            return;
        }

        if (Casting)
        {
            var vector = -Hand.transform.up;
            var start = Hand.transform.position + new Vector3(-0.08f, -0.01f, 0.0f);

            if (!missed && Physics.SphereCast(start, 5, vector, out RaycastHit hit, float.PositiveInfinity, LayerMask.GetMask("Ray")))
            {
                HiddenObjects.Instance.Show(IslandFX);
                IslandFX.position = hit.collider.bounds.center;
                teleportationAnchors = hit.transform.parent.GetComponentsInChildren<TeleportationAnchor>();
                foreach (var anchor in teleportationAnchors)
                    anchor.Hold = true;
                if (timeout == float.PositiveInfinity)
                    timeout = Time.time + UseTime;
            }
            else
            {
                missed = true;
            }

            HiddenObjects.Instance.Show(BodySynchronizer.Instance.HandFX.transform);
        }
        else
        {
            missed = false;
            timeout = float.PositiveInfinity;
            ResetVisuals();
        }
    }

    private void ResetVisuals()
    {
        if (!HiddenObjects.Instance.IsHidden(IslandFX))
            HiddenObjects.Instance.Hide(IslandFX);
        if (!HiddenObjects.Instance.IsHidden(BodySynchronizer.Instance.HandFX.transform))
            HiddenObjects.Instance.Hide(BodySynchronizer.Instance.HandFX.transform);
        if (teleportationAnchors != null)
        {
            foreach (var anchor in teleportationAnchors)
                anchor.Hold = false;
            teleportationAnchors = null;
        }
    }
}
