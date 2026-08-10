using UnityEngine;

public class MissileController : MonoBehaviour
{
    private Transform enemy;
    private Rigidbody2D rb;
    private float speed = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemy =GameObject.FindGameObjectWithTag("Enemy").transform;
    }
    void FixedUpdate()
    {
        if (enemy == null) return;

        Vector2 direction = (enemy.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
