using UnityEngine;
using UnityEngine.Networking;

[RequireComponent(typeof(Renderer))]
public class PlayerHeadSelector : MonoBehaviour
{
    public string PlayerName = "";

    private string previousName;
    private Renderer headRenderer;

    private void Start()
    {
        headRenderer = GetComponent<Renderer>();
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
            var old = headRenderer.material.mainTexture;
            headRenderer.material.mainTexture = texture;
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

    public void Select()
    {
        foreach (var head in transform.parent.GetComponentsInChildren<PlayerHeadSelector>())
            head.Deselect();
        headRenderer.material.SetColor("_Color", new Color(0, 1, 0, .5f));
    }

    public void Deselect()
    {
        headRenderer.material.SetColor("_Color", Color.white);
    }
}
