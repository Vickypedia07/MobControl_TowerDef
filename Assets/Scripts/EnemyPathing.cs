using UnityEngine;

public class EnemyPathing : MonoBehaviour
{
    private float speed = 2f;
    private float upSpeed = 0.05f;
    private float width = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector3 target = Vector3.zero;
    private float direction = 1f;

    // Update is called once per frame
    void Update()
    {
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
                Destroy(gameObject);
            }
        }
        transform.position = pos;
    }
}
