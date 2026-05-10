using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent (typeof(Rigidbody))]
public class CueStick : MonoBehaviour
{
    public Transform Ghost;
    public Rigidbody Prefab;

    private bool controllerInsideHandle;

    private void Update()
    {
        OVRInput.Update();
        if (controllerInsideHandle && OVRInput.Get(OVRInput.RawButton.RIndexTrigger))
        {
            transform.position = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
            if (OVRInput.Get(OVRInput.RawButton.LIndexTrigger))
            {
                transform.LookAt(OVRInput.GetLocalControllerPosition(OVRInput.Controller.LTouch));
                transform.RotateAround(transform.position, transform.right, 90);
            }
        }
    }

    private void FixedUpdate()
    {
        OVRInput.FixedUpdate();
        Prefab.MovePosition(Ghost.position);
        Prefab.MoveRotation(Ghost.rotation);
    }

    private void OnTriggerEnter(Collider other)
    {
        controllerInsideHandle = true;
    }

    private void OnTriggerExit(Collider other)
    {
        controllerInsideHandle = false;
    }
}
