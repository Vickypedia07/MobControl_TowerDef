using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    private float spawnRate = 2f;
    private float enemySpeed = 3f;
    private float startDelay = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnEnemy", startDelay, spawnRate);
    }

    // Update is called once per frame
    void SpawnEnemy()
    {
        Vector3[] spawnPos = new Vector3[2];
        spawnPos[0] = new Vector3(10.5f, 1f, -7.5f);
        spawnPos[1] = new Vector3(-10.5f, 1f, 7.5f);
        Instantiate(enemyPrefab, spawnPos[Random.Range(0, spawnPos.Length)], Quaternion.identity);
        
    }
}
