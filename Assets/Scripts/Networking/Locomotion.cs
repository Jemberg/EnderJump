using UnityEngine;

public class Locomotion : MonoBehaviour
{
    public Transform direction;

    private void Update()
    {
        var leftStick = OVRInput.Get(OVRInput.RawAxis2D.LThumbstick) * Time.deltaTime;
        var rightStick = OVRInput.Get(OVRInput.RawAxis2D.RThumbstick);
        var forward = direction.forward;
        forward.y = 0;
        forward = forward.normalized;
        var right = direction.right;
        right.y = 0;
        right = right.normalized;
        transform.Translate(leftStick.y * forward + leftStick.x * right, Space.World);
        transform.Rotate(0, rightStick.x, 0);
    }
}
