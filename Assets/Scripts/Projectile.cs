using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15f;
    private Vector3 moveDirection;
    private Camera mainCamera;

    private float upperBound = 7.5f;
    private float leftBound = 10.5f;
    private GameManager gameManager;
    public ParticleSystem explosion;
    

    public void Launch(Vector3 direction)
    {
        moveDirection = direction.normalized;
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += moveDirection*speed*Time.deltaTime;
        if(transform.position.z > upperBound || transform.position.z < -upperBound || transform.position.x < -leftBound || transform.position.x > leftBound)
        {
            Destroy(gameObject);
        }
        
    }



    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            if(gameManager.isGameActive)
            {
                ParticleSystem fx = Instantiate(explosion, other.transform.position + Vector3.up * 0.5f,explosion.transform.rotation);
                fx.Play();
                Destroy(fx.gameObject, 2f);
                Destroy(gameObject);
                Destroy(other.gameObject);
                gameManager.UpdateScore(10);
                
            }
            
        }
        
    }
    
}
