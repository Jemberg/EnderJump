using UnityEngine;

public class ClassSelector : MonoBehaviour
{
    public BodySynchronizer BodySynchronizer;
    public GameObject PrefabA;
    public GameObject PrefabB;

    private bool controllersActive;

    private void Update()
    {
        // Poll hand tracking status
        // Swap Prefab if necessary
        bool controllersActiveCurrent = ((OVRInput.GetActiveController() & OVRInput.Controller.RTouch) | (OVRInput.GetActiveController() & OVRInput.Controller.LTouch)) != 0;
        if (controllersActive != controllersActiveCurrent || !BodySynchronizer.Prefab)
        {
            BodySynchronizer.DespawnBody();
            BodySynchronizer.Prefab = controllersActiveCurrent ? PrefabB : PrefabA;
            BodySynchronizer.SpawnBody();
            controllersActive = controllersActiveCurrent;
        }

        // TODO: Notify players if both have same input method
    }
}
