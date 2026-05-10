using System;
using UnityEngine;

[RequireComponent(typeof(Colliding))]
public class Ray : MonoBehaviour
{
    public float MinDistance = 0.2f;
    public Renderer RayRenderer;
    public Transform Visual;
    private Colliding myCollidingThing;
    private Collider previous;
    private float visualZOffset;

    public float CurrentDistance { get; private set; }
    public bool PointingAtObject => previous != null;

    private void Start()
    {
        myCollidingThing = GetComponent<Colliding>();
        visualZOffset = Visual.localPosition.z - Visual.localScale.y;
    }

    private void Update()
    {
        bool controller = (OVRInput.GetActiveController() & OVRInput.Controller.RTouch) != 0;
        if (RayRenderer.enabled && !controller)
            RayRenderer.enabled = false;

        if (controller)
        {
            // Raycasting
            var raycast = Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, float.PositiveInfinity, ~Physics.IgnoreRaycastLayer);
            raycast = raycast && hit.distance >= MinDistance && hit.collider.GetComponent<Selectable>();
            CurrentDistance = hit.distance;

            if (raycast)
            {
                Visual.localScale = new Vector3(Visual.localScale.x, (hit.distance - visualZOffset) / 2, Visual.localScale.z);
                Visual.localPosition = Vector3.forward * (Visual.localScale.y + visualZOffset);

                if (previous != null && previous != hit.collider)
                {
                    myCollidingThing.OnTriggerExit(previous);
                    previous = null;
                }
                if (previous == null)
                {
                    RayRenderer.enabled = true;
                    myCollidingThing.OnTriggerEnter(hit.collider);
                    previous = hit.collider;
                }
            }
            else
            {
                if (previous != null)
                {
                    // Don't lose ray when holding object
                    var selectable = previous.GetComponent<Selectable>();
                    if (!selectable.Selected || selectable.Multi || selectable.ToggleMode)
                    {
                        RayRenderer.enabled = false;
                        myCollidingThing.OnTriggerExit(previous);
                        previous = null;
                    }
                }
            }
        }
    }
}
