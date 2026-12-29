using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameManager gameManager;
    private float spawnRate = 5f;
    
    private float startDelay = 1f;
    private float minDelay = 1f;
    private float decrement = 0.2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("SpawnEnemy", startDelay);
    }

    // Update is called once per frame
    void SpawnEnemy()
    {
        if(!gameManager.isGameActive) return;
        
        Vector3[] spawnPos = new Vector3[2];
        spawnPos[0] = new Vector3(10.5f, 1f, -7.5f);
        spawnPos[1] = new Vector3(-10.5f, 1f, 7.5f);
        Instantiate(enemyPrefab, spawnPos[Random.Range(0, spawnPos.Length)], Quaternion.identity);

        Invoke("SpawnEnemy", spawnRate);
        spawnRate = Mathf.Max(minDelay, spawnRate - decrement);
        
        
    }
}
