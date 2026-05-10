using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using HCIKonstanz.Colibri.Synchronization;

[RequireComponent(typeof(SphereCollider))]
public class Controller : MonoBehaviour
{
    public Color Highlighted;
    public Color Selected;
    public OVRHand LeftHand;
    public OVRHand RightHand;
    public Vector3 HandColliderOffset;
    public Ray Ray;

    public Colliding[] colliders;

    private Selectable candidate;
    private bool candidateExitedWhileHolding;
    private SphereCollider controllerCollider;
    private bool previousFramePinchedLeft;
    private bool previousFramePinchedRight;
    private float previousDistance;
    private Quaternion previousRotation;
    private Vector3 previousPosition;
    private Vector3 previousUp;
    private Vector3 rayStartVector;
    private Queue <Vector3> previousThrowVelocity;
    private Vector3 throwPreviousPosition;
    private float initialDistance;
    private Vector3 initialScale;

    public static Controller Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        previousThrowVelocity = new Queue <Vector3>();
        controllerCollider = GetComponent<SphereCollider>();
        foreach (var collider in colliders)
        {
            collider.TriggerEnter += TriggerEnter;
            collider.TriggerExit += TriggerExit;
        }
    }

    private void Update()
    {
        bool controller = (OVRInput.GetActiveController() & OVRInput.Controller.RTouch) != 0;
        controllerCollider.center = controller ? Vector3.zero : HandColliderOffset;

        bool pinchingLeft = LeftHand.GetFingerIsPinching(OVRHand.HandFinger.Thumb) && LeftHand.GetFingerIsPinching(OVRHand.HandFinger.Index);
        bool pinchedLeft = !previousFramePinchedLeft && pinchingLeft;
        bool unPinchedLeft = previousFramePinchedLeft && !pinchingLeft;
        previousFramePinchedLeft = pinchingLeft;

        bool pinchingRight = RightHand.GetFingerIsPinching(OVRHand.HandFinger.Thumb) && RightHand.GetFingerIsPinching(OVRHand.HandFinger.Index);
        bool pinchedRight = !previousFramePinchedRight && pinchingRight;
        bool unPinchedRight = previousFramePinchedRight && !pinchingRight;
        previousFramePinchedRight = pinchingRight;

        if (previousThrowVelocity.Count == 10)
            previousThrowVelocity.Dequeue();
        previousThrowVelocity.Enqueue(transform.position - throwPreviousPosition);
        Vector3 sumVelocity = previousThrowVelocity.Aggregate(Vector3.zero, (currentSum, vector) => currentSum + vector);
        Vector3 averageVelocity = sumVelocity / previousThrowVelocity.Count;
        throwPreviousPosition = transform.position;

        void CheckExitedWhileHolding()
        {
            if (candidateExitedWhileHolding)
            {
                candidate.Exit();
                candidateExitedWhileHolding = false;
                candidate = null;
            }
        }

        if (candidate && candidate.Scalable && (pinchingLeft && pinchedRight || pinchedLeft && pinchingRight))
        {
            candidate.Select();
            initialDistance = Vector3.Distance(LeftHand.PointerPose.position, RightHand.PointerPose.position);
            initialScale = candidate.transform.localScale;
        }

        if (candidate && candidate.Scalable && (unPinchedLeft || unPinchedRight))
        {
            candidate.Deselect();
            CheckExitedWhileHolding();
        }

        if (candidate && candidate.Scalable && candidate.Selected)
        {
            var distance = Vector3.Distance(LeftHand.PointerPose.position, RightHand.PointerPose.position);
            candidate.transform.localScale = initialScale * (distance / initialDistance);
        }


        if (candidate && !candidate.Multi && !candidate.Rotating && !candidate.Scalable && (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger) || pinchedRight))
        {
            candidate.Select();
            if (candidate.Movable)
                candidate.SetParent(transform);
            previousDistance = Ray.CurrentDistance;
            previousPosition = transform.position;
        }

        // If candidate is not multi, rotating or scalable, and is being let go via controller or right pinch.
        if (candidate && !candidate.Multi && !candidate.Rotating && !candidate.Scalable && (OVRInput.GetUp(OVRInput.RawButton.RIndexTrigger) || unPinchedRight))
        {
            candidate.Deselect();
            if (candidate.Movable)
                candidate.SetParent(null);

            if (candidate.Throwable && !Ray.PointingAtObject)
            {
                candidate.GetComponent<SyncTransform>().PhysicsAuthority = true;
                candidate.GetComponent<Rigidbody>().velocity = averageVelocity * 250f;
            }

            CheckExitedWhileHolding();
        }

        if (candidate && !candidate.Multi && !candidate.ToggleMode && !candidate.Selected && !candidate.Scalable && OVRInput.GetDown(OVRInput.RawButton.RHandTrigger))
        {
            Ray.gameObject.SetActive(false);
            candidate.Select();
            candidate.Rotating = true;
            previousPosition = transform.position;
            previousRotation = transform.rotation;
            rayStartVector = transform.forward;
            previousUp = Vector3.ProjectOnPlane(transform.up, rayStartVector);
        }

        if (candidate && candidate.Rotating && OVRInput.GetUp(OVRInput.RawButton.RHandTrigger))
        {
            Ray.gameObject.SetActive(true);
            candidate.Deselect();
            candidate.Rotating = false;
            CheckExitedWhileHolding();
        }

        if (candidate && candidate.Selected && !candidate.Multi && !candidate.ToggleMode && !candidate.Scalable)
        {
            if (candidate.Movable)
            {
                if (Ray.PointingAtObject)
                {
                    if (candidate.Rotating)
                    {
                        var difference = (transform.position - previousPosition) * 250f;
                        var perp = Vector3.Cross(rayStartVector, Vector3.down);
                        var perpUp = Vector3.Cross(rayStartVector, perp);
                        var movement = Vector3.Project(difference, perp);
                        var rayStartFlat = new Vector3(rayStartVector.x, 0, rayStartVector.z);
                        var rot = Quaternion.AngleAxis(Vector3.SignedAngle(rayStartFlat, Vector3.forward, Vector3.up), Vector3.up);
                        var axis = rot * movement;
                        var currentUp = Vector3.ProjectOnPlane(transform.up, rayStartVector);
                        var rotDifference = Vector3.SignedAngle(previousUp, currentUp, rayStartVector);
                        candidate.transform.rotation = Quaternion.AngleAxis(-axis.x, perpUp)
                            * Quaternion.AngleAxis(difference.y, perp)
                            * Quaternion.AngleAxis(rotDifference, rayStartVector)
                            * candidate.transform.rotation;
                        previousPosition = transform.position;
                        previousRotation = transform.rotation;
                        previousUp = currentUp;
                    }
                    else
                    {
                        var step = OVRInput.Get(OVRInput.RawAxis2D.RThumbstick).y * Time.deltaTime;
                        if (previousDistance + step > Ray.MinDistance)
                        {
                            previousDistance += step;
                            candidate.transform.Translate(step * transform.forward.normalized, Space.World);
                            candidate.transform.LookAt(transform);
                        }
                    }
                }
                else
                {
                    if (candidate.Rotating)
                    {
                        var difference = transform.rotation * Quaternion.Inverse(previousRotation);
                        candidate.transform.localRotation = difference * candidate.transform.localRotation;
                        previousRotation = transform.rotation;
                    }
                }
            }
            else if (candidate.Constrained)
            {
                var boundary = candidate.ConstraintSpace.bounds;
                var candidateBounds = candidate.GetComponent<BoxCollider>().bounds;
                var step = transform.position - previousPosition;
                step.y = 0;

                var contains = boundary.Contains(candidateBounds.center + candidateBounds.extents + step) && boundary.Contains(candidateBounds.center - candidateBounds.extents + step);
                var contains2 = boundary.Contains(candidateBounds.center + candidateBounds.extents + step * 10) && boundary.Contains(candidateBounds.center - candidateBounds.extents + step * 10);

                if (contains || contains2)
                    candidate.transform.Translate(step, Space.World);

                previousPosition = transform.position;
            }
        }

        OVRInput.Update();
    }

    private void TriggerEnter(Collider other)
    {
        Selectable selectable = other.GetComponent<Selectable>();

        if (selectable)
            selectable.Contacts++;

        if (candidate && candidate.Selected && !candidate.Multi && !candidate.ToggleMode)
        {
            if (selectable == candidate)
                candidateExitedWhileHolding = false;
            return;
        }

        if (selectable && (!selectable.Scalable || selectable.Contacts >= 2))
        {
            selectable.Enter();
            candidate = selectable;
        }
    }

    private void TriggerExit(Collider other)
    {
        Selectable selectable = other.GetComponent<Selectable>();

        if (selectable)
            selectable.Contacts--;

        if (candidate && candidate.Selected && !candidate.Multi && !candidate.ToggleMode)
        {
            if (selectable == candidate)
                candidateExitedWhileHolding = true;
            return;
        }

        if (selectable)
        {
            selectable.Exit();
            if (candidate == selectable)
                candidate = null;
        }
    }
}
