using UnityEngine;

public class EBulletController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {
        //画面外に出たら消す
        if (transform.position.y > 6f ||
            transform.position.y < -6f ||
            transform.position.x > 2.7f ||
            transform.position.x < -2.7f)
        {
            Destroy(gameObject);
        }
    }
    
    public void SetDirection(Vector2 dir)
    {
        rb.linearVelocity = dir.normalized * speed;
    }
}
