using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HCIKonstanz.Colibri.Synchronization;

public class FadeBlack : SyncBehaviour<FadeBlack>
{
    [Sync]
    public float Alpha;

    public float Speed = 5f;

    public static FadeBlack Instance;
    private Renderer coverRenderer;
    private float alpha;
    private bool fadeBack;

    private void Start()
    {
        Instance = this;
        coverRenderer = GetComponent<Renderer>();
    }

    private void Update()
    {
        if (Alpha == 0)
        {
            fadeBack = false;
            StopAllCoroutines();
        }

        alpha = coverRenderer.material.GetColor("_Color").a;
        if (alpha > Alpha || fadeBack)
        {
            alpha = Mathf.Clamp01(alpha - Time.deltaTime * Speed);
            coverRenderer.material.SetColor("_Color", new Color(0, 0, 0, alpha));
        }
        else if (alpha < Alpha)
        {
            alpha = Mathf.Clamp01(alpha + Time.deltaTime * Speed);
            coverRenderer.material.SetColor("_Color", new Color(0, 0, 0, alpha));
            if (alpha == 1f)
            {
                fadeBack = true;
                StartCoroutine(Restore());
            }
        }
    }

    private IEnumerator Restore()
    {
        yield return new WaitForSeconds(1);
        Alpha = 0f;
    }
}
