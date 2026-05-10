using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using HCIKonstanz.Colibri.Synchronization;

public class PlayerHead : GenericSyncTransform<PlayerHead>
{
    public Renderer HeadRenderer;

    [Sync]
    public string PlayerName = "";

    [Sync, HideInInspector]
    public int LifeTime = 5;

    private string previousName;

    private void Start()
    {
        if (!HeadRenderer)
            HeadRenderer = GetComponent<Renderer>();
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

    private async void Get(string url)
    {
        var request = UnityWebRequest.Get(url);
        await request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.Success)
        {
            var texture = new Texture2D(0, 0);
            texture.filterMode = FilterMode.Point;
            texture.LoadImage(request.downloadHandler.data);
            var old = HeadRenderer.material.mainTexture;
            HeadRenderer.material.mainTexture = texture;
            Destroy(old);
        }
        else
        {
            Debug.LogError($"Skin download from https://minotar.net/skin/{PlayerName} failed with response {request.responseCode}");
        }
    }

    private void Update()
    {
        if (PlayerName == previousName || string.IsNullOrWhiteSpace(PlayerName))
            return;
        previousName = PlayerName;

        Get($"https://minotar.net/skin/{PlayerName}");
    }
}
