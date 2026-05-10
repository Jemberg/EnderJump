using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class BilliardBall : MonoBehaviour
{
    [Range(1, 15)]
    public int Number = 1;
    public Material[] Materials;

    private void Start()
    {
        GetComponent<Renderer>().material = Materials[Number - 1];
    }
}
