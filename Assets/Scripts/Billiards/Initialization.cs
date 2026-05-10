using UnityEngine;

public class Initialization : MonoBehaviour
{
    public GameObject CueBallPrefab;
    public GameObject BallPrefab;

    private void Start()
    {
        float diameter = BallPrefab.transform.localScale.x;

        var cueBall = Instantiate(CueBallPrefab, new Vector3(0, 0, -5 * diameter) + transform.position, Quaternion.identity, transform);
        cueBall.name = "Cue Ball";

        for (int i = 0; i < 14; i++)
        {
            var position = GetPositionInPyramid(i + 1, diameter);
            var ball = Instantiate(BallPrefab, position + Vector3.up * diameter + transform.position, Quaternion.identity, transform);
            ball.GetComponent<BilliardBall>().Number = i + 1;
            ball.name = "Ball " + (i + 1);
        }

        var lastBall = Instantiate(BallPrefab, Vector3.down * diameter * 2 + transform.position, Quaternion.identity, transform);
        lastBall.GetComponent<BilliardBall>().Number = 15;
        lastBall.name = "Ball 15";
    }

    private void Update()
    {
        if (OVRInput.GetDown(OVRInput.RawButton.A))
        {
            foreach (Transform child in transform)
                Destroy(child.gameObject);
            Start();
        }
    }

    private Vector3 GetPositionInPyramid(int n, float space)
    {
        int layer = (int)(Mathf.Pow(3 * n, 1 / 3f) + 0.5f); // Mikael Aaltonen, oeis.org, A074279
        int index = n - layer * (layer - 1) * (2 * layer - 1) / 6; // Mikael Aaltonen, oeis.org, A064866
        index -= 1;
        var x = index / layer - (layer - 1f) / 2;
        var y = -layer + 1;
        var z = index % layer - (layer - 1f) / 2;
        return new Vector3(x, y, z) * space;
    }
}
