using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HCIKonstanz.Colibri.Synchronization;

public class SyncPlayer : SyncBehaviour<SyncPlayer>
{
    public Transform Head;
    public Transform LeftHand;
    public Transform RightHand;
    public Transform ForceFX;

    public GameObject[] HideForSelf;

    [Sync, HideInInspector]
    public int LifeTime = 5;

    public static List<SyncPlayer> players;

    private void Start()
    {
        if (players == null)
            players = new List<SyncPlayer>();
        players.Add(this);
        if (transform.parent)
        {
            foreach (var obj in HideForSelf)
                obj.SetActive(false);
        }
        else
        {
            StartCoroutine(CheckLifetime());
        }
    }

    private IEnumerator CheckLifetime()
    {
        while (true)
        {
            LifeTime -= 1;
            if (LifeTime <= 0)
            {
                players.Remove(this);
                Destroy(gameObject);
            }
            yield return new WaitForSeconds(1f);
        }
    }
}
