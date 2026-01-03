using UnityEngine;

public class TileObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float[] lanes = { -2f, 0f, 2f };

    void Start()
    {
        int obstacleCount = Random.Range(1, 3);

        for (int i = 0; i < obstacleCount; i++)
        {
            float x = lanes[Random.Range(0, lanes.Length)];
            float z = Random.Range(5f, 45f);

            Vector3 pos = transform.position + new Vector3(x, 1f, z);
            Instantiate(obstaclePrefab, pos, Quaternion.identity, transform);
        }
    }
}
