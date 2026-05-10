using System.Collections;
using UnityEngine;
using HCIKonstanz.Colibri.Synchronization;

public class SyncLifetimeTransform : GenericSyncTransform<SyncLifetimeTransform>
{
    [Sync, HideInInspector]
    public int LifeTime = 5;

    private void Start()
    {
        if (!transform.parent)
            StartCoroutine(CheckLifetime());
    }

    private IEnumerator CheckLifetime()
    {
        while (true)
        {
            LifeTime -= 1;
            if (LifeTime <= 0)
                Destroy(gameObject);
            yield return new WaitForSeconds(1f);
        }
    }
}
