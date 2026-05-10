using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using HCIKonstanz.Colibri.Synchronization;

public class Wand : MonoBehaviour
{
    public Transform PearlSpot;
    public GameObject Effects;
    public float ThrowPower = 250;

    private Transform EnderPearl;
    private Queue<Vector3> previousThrowVelocity = new();
    private Vector3 throwPreviousPosition;

    private void Update()
    {
        if (previousThrowVelocity.Count == 10)
            previousThrowVelocity.Dequeue();
        previousThrowVelocity.Enqueue(transform.position - throwPreviousPosition);
        Vector3 sumVelocity = previousThrowVelocity.Aggregate(Vector3.zero, (currentSum, vector) => currentSum + vector);
        Vector3 averageVelocity = sumVelocity / previousThrowVelocity.Count;
        throwPreviousPosition = transform.position;

        if (EnderPearl && !OVRInput.Get(OVRInput.RawButton.RIndexTrigger, OVRInput.Controller.RTouch))
        {
            var hitTime = TeleportationAnchor.CheckAllHits(EnderPearl.transform.position, averageVelocity * ThrowPower);
            {
                Debug.Log(hitTime);
                if (hitTime > 0)
                    StartCoroutine(DelayFade(hitTime - 0.5f));
            }

            EnderPearl.SetParent(null, true);
            EnderPearl.GetComponent<SyncLifetimeTransform>().isKinematic = false;
            EnderPearl.GetComponent<Rigidbody>().isKinematic = false;
            EnderPearl.GetComponent<Rigidbody>().velocity = averageVelocity * ThrowPower;
            EnderPearl.GetComponent<EnderPearl>().Thrown = true;
            EnderPearl = null;
        }
    }

    private IEnumerator DelayFade(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        FadeBlack.Instance.Alpha = 1;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!EnderPearl && other.CompareTag("EnderPearl") && OVRInput.Get(OVRInput.RawButton.RIndexTrigger))
        {
            BodySynchronizer.Instance.EnderPearl = other.GetComponent<SyncLifetimeTransform>();
            EnderPearl = other.transform;
            EnderPearl.SetParent(PearlSpot);
            EnderPearl.localPosition = Vector3.zero;
            EnderPearl.GetComponent<SyncLifetimeTransform>().PhysicsAuthority = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnderPearl"))
        {
            var pearl = other.GetComponent<EnderPearl>();
            pearl.Select();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("EnderPearl"))
        {
            var pearl = other.GetComponent<EnderPearl>();
            pearl.Deselect();
        }
    }
}
