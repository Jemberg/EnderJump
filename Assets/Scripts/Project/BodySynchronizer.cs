using System.Collections;
using UnityEngine;
using HCIKonstanz.Colibri.Synchronization;

public class BodySynchronizer : MonoBehaviour
{
    public Transform Head;
    public Transform LeftHand;
    public Transform RightHand;
    public SyncLifetimeTransform HandFX;
    public GameObject Prefab;
    public SyncLifetimeTransform EnderPearl;

    [HideInInspector]
    public SyncPlayer Player;

    private GameObject body;
    private SyncLifetimeTransform leftHand;
    private SyncLifetimeTransform rightHand;
    private PlayerHead head;

    public static BodySynchronizer Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (Prefab)
            SpawnBody();
    }

    public void SetSkin(string name)
    {
        if (head)
            head.PlayerName = name;
    }

    public void SpawnBody()
    {
        body = Instantiate(Prefab);
        Player = body.GetComponentInChildren<SyncPlayer>();
        leftHand = Player.LeftHand.GetComponent<SyncLifetimeTransform>();
        rightHand = Player.RightHand.GetComponent<SyncLifetimeTransform>();
        if (Player.ForceFX)
            HandFX = Player.ForceFX.GetComponent<SyncLifetimeTransform>();
        else
            HandFX = null;
        head = body.GetComponentInChildren<PlayerHead>();
        StartCoroutine(KeepAlive());
    }

    public void DespawnBody()
    {
        StopAllCoroutines();
        Destroy(body);
        Player = null;
    }

    private void Update()
    {
        if (Player && Player.Head && Player.LeftHand && Player.RightHand)
        {
            Player.Head.SetPositionAndRotation(Head.position, Head.rotation);
            Player.LeftHand.SetPositionAndRotation(LeftHand.position, LeftHand.rotation);
            Player.RightHand.SetPositionAndRotation(RightHand.position, RightHand.rotation);
        }
        else if (Prefab)
        {
            // Respawn after sleep
            DespawnBody();
            SpawnBody();
        }
    }

    private IEnumerator KeepAlive()
    {
        while (true)
        {
            Player.LifeTime = 5;
            leftHand.LifeTime = 5;
            rightHand.LifeTime = 5;
            head.LifeTime = 5;
            if (HandFX)
                HandFX.LifeTime = 5;
            if (EnderPearl)
                EnderPearl.LifeTime = 5;
            yield return new WaitForSeconds(1f);
        }
    }
}
