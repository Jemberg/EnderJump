using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Representation_Sync : MonoBehaviour
{
    public RoleSelector RoleSelector;

    [Header("Player")]
    public Transform leftHand;
    public Transform rightHand;
    public Transform head;
    public OVRRuntimeController leftController;
    public OVRRuntimeController rightController;
    public Transform ray;
    public OVRMeshRenderer leftHandRenderer;
    public SkinnedMeshRenderer leftHandSkinnedMeshRenderer;
    public OVRMeshRenderer rightHandRenderer;
    public SkinnedMeshRenderer rightHandSkinnedMeshRenderer;
    public Collider defaultCollider;
    public Collider magicWandCollider;

    [Header("Thrower")]
    public Transform throwerLeftHand;
    public Transform throwerRightHand;
    public Transform throwerHead;

    [Header("Defender")]
    public Transform defenderLeftHand;
    public Transform defenderRightHand;
    public Transform defenderHead;

    private RoleSelector.Role previousRole = RoleSelector.Role.None;

    void Update()
    {
        if (RoleSelector.MyRole == RoleSelector.Role.Thrower) 
        {
            throwerLeftHand.position = leftHand.position;
            throwerLeftHand.rotation = leftHand.rotation;
            throwerRightHand.position = rightHand.position;
            throwerRightHand.rotation = rightHand.rotation;
            throwerHead.position = head.position;
            throwerHead.rotation = head.rotation;
        }
        else if (RoleSelector.MyRole == RoleSelector.Role.Defender)
        {
            defenderLeftHand.position = leftHand.position;
            defenderLeftHand.rotation = leftHand.rotation;
            defenderRightHand.position = rightHand.position;
            defenderRightHand.rotation = rightHand.rotation;
            defenderHead.position = head.position;
            defenderHead.rotation = head.rotation;
        }

        if (RoleSelector.MyRole != previousRole)
        {
            if (RoleSelector.MyRole == RoleSelector.Role.Thrower)
            {
                // Disable hands
                leftHandRenderer.enabled = false;
                leftHandSkinnedMeshRenderer.enabled = false;
                rightHandRenderer.enabled = false;
                rightHandSkinnedMeshRenderer.enabled = false;
                // Disable controllers
                leftController.gameObject.SetActive(false);
                rightController.gameObject.SetActive(false);
                // Change colliders
                defaultCollider.enabled = false;
                magicWandCollider.enabled = true;
                // Tilt ray
                ray.localEulerAngles = Vector3.left * 45;
            }
            else if (RoleSelector.MyRole == RoleSelector.Role.Defender)
            {
                // Disable Hands
                leftHandRenderer.enabled = false;
                leftHandSkinnedMeshRenderer.enabled = false;
                rightHandRenderer.enabled = false;
                rightHandSkinnedMeshRenderer.enabled = false;
                // Change colliders
                defaultCollider.enabled = true;
                magicWandCollider.enabled = false;
                // Tilt ray
                ray.localEulerAngles = Vector3.zero;
            }
            else
            {
                // Enable hands
                leftHandRenderer.enabled = true;
                leftHandSkinnedMeshRenderer.enabled = true;
                rightHandRenderer.enabled = true;
                rightHandSkinnedMeshRenderer.enabled = true;
                // Enable controllers
                leftController.gameObject.SetActive(true);
                rightController.gameObject.SetActive(true);
                // Change colliders
                defaultCollider.enabled = true;
                magicWandCollider.enabled = false;
                // Tilt ray
                ray.localEulerAngles = Vector3.zero;
            }
            previousRole = RoleSelector.MyRole;
        }
    }
}