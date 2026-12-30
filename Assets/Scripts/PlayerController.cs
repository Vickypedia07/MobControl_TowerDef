using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private Camera mainCamera;
    public float rotationSpeed = 360f;
    public Projectile projectilePrefab;
    public GameManager gameManager;
    private Animator animator;
    private AudioSource fireSound;
    public AudioClip jump2;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        animator = GetComponentInChildren<Animator>();
        fireSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameManager.isGameActive) return;

        RotateTowardsMouse();        
    }
    public void RotateTowardsMouse()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, Vector3.zero);
        if(plane.Raycast(ray, out float distance))
        {
            Vector3 mousePosition = ray.GetPoint(distance);
            Vector3 direction = (mousePosition - transform.position);
            direction.y = 0f;
            if(direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                if(Input.GetMouseButtonDown(0))
                {
                    animator.SetTrigger("Shoot");
                    fireSound.PlayOneShot(jump2,1.0f);
                    if(gameManager.score < 50)
                    {
                        Shoot(direction);
                    }
                    else if(gameManager.score >= 50 && gameManager.score < 100)
                    {
                        FirstUpgrade(direction);
                    }
                    else if(gameManager.score >= 100 && gameManager.score < 200)
                    {
                        SecondUpgrade(direction);
                    }
                    else if(gameManager.score >= 200)
                    {
                        ThirdUpgrade(direction);
                    }
                }
            }
        }
        
    }

    void Shoot(Vector3 direction)
    {
        Projectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.LookRotation(direction));
        projectile.Launch(direction);
    }

    void FirstUpgrade(Vector3 direction)
    {
        Shoot(direction);
        Shoot(-direction);
    }

    void SecondUpgrade(Vector3 direction)
    {
        Shoot(Quaternion.Euler(0f,-10f,0f)*direction);
        Shoot(Quaternion.Euler(0f,10f,0f)*direction);
    }

    void ThirdUpgrade(Vector3 direction)
    {
        
        Shoot(direction);
        Shoot(Quaternion.Euler(0f,90f,0f)*direction);
        Shoot(Quaternion.Euler(0f,45f,0f)*direction);
        Shoot(Quaternion.Euler(0f,135f,0f)*direction);
        Shoot(-direction);
        Shoot(Quaternion.Euler(0f,-135f,0f)*direction);
        Shoot(Quaternion.Euler(0f,-45f,0f)*direction);
        Shoot(Quaternion.Euler(0f,-90f,0f)*direction);
    }
}
