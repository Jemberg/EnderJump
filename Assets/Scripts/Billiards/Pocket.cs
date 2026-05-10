using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Pocket : MonoBehaviour
{
    public float SuctionPower = 100;

    private void OnTriggerEnter(Collider other)
    {
        other.attachedRigidbody.AddForce((transform.position - other.transform.position) * SuctionPower);
        other.gameObject.layer = LayerMask.NameToLayer("Exit Pocket");
    }

    private void OnTriggerExit(Collider other)
    {
        other.attachedRigidbody.useGravity = true;
        other.gameObject.layer = LayerMask.NameToLayer("Default");
    }
}
