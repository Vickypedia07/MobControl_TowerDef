using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private Camera mainCamera;
    public float rotationSpeed = 360f;
    public Projectile projectilePrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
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
                    Shoot(direction);
                }
            }
        }
        
    }

    void Shoot(Vector3 direction)
    {
        Projectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.LookRotation(direction));
        projectile.Launch(direction);
    }
}
