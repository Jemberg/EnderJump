using UnityEngine;
using UnityEngine.Events;
using HCIKonstanz.Colibri.Synchronization;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Renderer))]
public class Selectable : SyncBehaviour<Selectable>
{
    public bool Multi;
    public bool Movable;
    public bool Constrained;
    public bool ToggleMode;
    public bool Scalable;
    public bool Rotating;
    public bool Throwable;
    public BoxCollider ConstraintSpace;

    private bool selected;
    private Renderer myRenderer;
    private bool intersecting;
    private Color colorDefault;
    private Transform parent;
    private Rigidbody body;
    private bool previousGravity;

    public UnityEvent<EventArgs> OnToggled;
    public UnityEvent<EventArgs> OnSelected;
    public UnityEvent<EventArgs> OnDeselected;
    public UnityEvent<EventArgs> OnHighlighted;
    public UnityEvent<EventArgs> OnDehighlighted;

    [Sync]
    public bool Selected
    {
        get => selected;

        set
        {
            selected = value;
            UpdateState();
        }
    }

    public int Contacts { get; set; }

    private void Start()
    {
        myRenderer = GetComponent<Renderer>();
        colorDefault = myRenderer.material.color;
        parent = transform.parent;
        body = GetComponent<Rigidbody>();
        previousGravity = body.useGravity;
    }

    private void UpdateState()
    {
        if (intersecting)
        {
            if (Selected)
            {
                myRenderer.material.color = Controller.Instance.Selected;
            }
            else
            {
                myRenderer.material.color = Controller.Instance.Highlighted;
            }
        }
        else
        {
            if (Selected)
            {
                myRenderer.material.color = Controller.Instance.Selected;
            }
            else
            {
                myRenderer.material.color = colorDefault;
            }
        }
    }

    public void Select()
    {
        if (ToggleMode)
        {
            var e = new EventArgs(this);
            OnToggled.Invoke(e);
            if (e.Cancel)
                return;
            Selected = !Selected;
        }
        else
        {
            if (!Selected)
            {
                var e = new EventArgs(this);
                OnSelected.Invoke(e);
            }
            Selected = true;
        }
        UpdateState();
    }

    public void Deselect()
    {
        if (!ToggleMode)
        {
            if (Selected)
            {
                var e = new EventArgs(this);
                OnDeselected.Invoke(e);
            }
            Selected = false;
            UpdateState();
        }
    }


    public void Enter()
    {
        if (Multi)
        {
            Select();
        }
        else
        {
            if (!intersecting)
            {
                var e = new EventArgs(this);
                OnHighlighted.Invoke(e);
            }
            intersecting = true;
            UpdateState();
        }
    }

    public void Exit()
    {
        if (!Multi)
        {
            if (intersecting)
            {
                var e = new EventArgs(this);
                OnDehighlighted.Invoke(e);
            }
            intersecting = false;
            UpdateState();
        }
    }

    public void SetParent(Transform newParent)
    {
        // What to do when constrained?
        // Idea: Ignore this here

        if (newParent)
        {
            transform.SetParent(newParent);
            body.useGravity = false;
            body.isKinematic = true;
        }
        else
        {
            transform.SetParent(parent);
            body.useGravity = previousGravity;
            body.isKinematic = false;
        }
    }
}
