using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject Prefab;
    public Transform Parent;
    public GameObject Spawned;

    public void Spawn()
    {
        if (!Spawned)
        {
            Spawned = Instantiate(Prefab);
            Spawned.transform.position = Parent.position + new Vector3(0.0f, 0.1f, 0.1f);
            var syncLifetimeTransform = Spawned.GetComponent<SyncLifetimeTransform>();
            BodySynchronizer.Instance.EnderPearl = syncLifetimeTransform;
        }
    }
}
