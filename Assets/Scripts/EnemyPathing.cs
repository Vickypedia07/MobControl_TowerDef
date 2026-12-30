using UnityEngine;

public class EnemyPathing : MonoBehaviour
{
    private float speed = 5f;
    private float upSpeed = 0.25f;
    private float width = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector3 target = Vector3.zero;
    private float direction = 1f;
    private GameManager gameManager;
    private AudioSource death;
    public AudioClip deathSound;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        death = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameManager.isGameActive) return;

        Vector3 pos = transform.position;
        if(pos.x > width) direction = -1f;
        if(pos.x < -width) direction = 1f;

        if(pos.z != target.z)
        {
            pos.x += direction * speed * Time.deltaTime;
            pos.z = Mathf.MoveTowards(pos.z, target.z, upSpeed * Time.deltaTime);
        }
        else
        {
            pos.x = Mathf.MoveTowards(pos.x, target.x, speed*Time.deltaTime);
            if(pos.x == target.x)
            {
                AudioSource.PlayClipAtPoint(deathSound, Camera.main.transform.position);
                Destroy(gameObject);
                gameManager.GameOver();
                
            }
        }
        Vector3 move = pos-transform.position;
        if(move != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(move);
        }
        transform.position = pos;
    }
}
