using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float Speed = 60f;

    private void Update()
    {
        transform.Rotate(Vector3.forward * Speed * Time.deltaTime);
    }
}
