using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HCIKonstanz.Colibri.Synchronization;

public class EnderPearl : MonoBehaviour
{
    public Material Default;
    public Material Highlight;
    public Renderer Shell;
    public GameObject Effect;
    public bool Thrown;

    public void Select()
    {
        Shell.material = Highlight;
    }

    public void Deselect()
    {
        Shell.material = Default;
    }

    private void Start()
    {
        Reset.Instance.Do += Despawn;
    }

    private void OnDestroy()
    {
        Reset.Instance.Do -= Despawn;
    }

    private void Despawn()
    {
        Destroy(gameObject);
    }

    private void Update()
    {
        if (transform.position.y < -5)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (Thrown)
        {
            var anchor = collision.collider.gameObject.GetComponent<TeleportationAnchor>();
            // Make sure we hit on top: At anchor level or above
            if (anchor && anchor.Anchor.position.y < collision.GetContact(0).point.y + 0.1f)
            {
                BodySynchronizer.Instance.transform.SetParent(anchor.Anchor);
                BodySynchronizer.Instance.transform.localPosition = Vector3.zero;

                // Make sound
                // Make visuals
                Instantiate(Effect, anchor.Anchor, false);
                // Fade to black to show that we have learned about disorientation
            }
            Destroy(gameObject);
        }
    }
}
