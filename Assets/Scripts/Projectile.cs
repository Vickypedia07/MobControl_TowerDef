using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15f;
    private Vector3 moveDirection;
    private Camera mainCamera;

    private float upperBound = 7.5f;
    private float leftBound = 10.5f;
    public int score = 0;
    

    public void Launch(Vector3 direction)
    {
        moveDirection = direction.normalized;
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        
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
            
            Destroy(gameObject);
            Destroy(other.gameObject);
            score += 10;
        }
        
    }
    
}
