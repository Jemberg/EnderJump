using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkinSelector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var skin = other.GetComponent<PlayerHeadSelector>();
        if (skin)
        {
            skin.Select();
            BodySynchronizer.Instance.SetSkin(skin.PlayerName);
        }
    }
}
