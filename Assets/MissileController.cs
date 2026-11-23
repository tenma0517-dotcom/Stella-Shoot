using UnityEngine;

public class MissileController : MonoBehaviour
{
    private Transform enemy;
    private Rigidbody2D rb;
    [SerializeField] private float speed = 5.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject enemyObject = GameObject.FindGameObjectWithTag("Enemy");
        if (enemyObject != null)
        {
            enemy = enemyObject.transform;
        }
    }
    void FixedUpdate()
    {
        if (enemy == null) 
        {
            rb.linearVelocity = Vector2.up * speed;
            return;
        } 
        //敵を追尾する
        Vector2 direction = (enemy.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        //画面外に出たら消す
        if (transform.position.y > 6f ||
            transform.position.y < -6f ||
            transform.position.x > 2.7f ||
            transform.position.x < -2.7f)
        {
            Destroy(gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(gameObject); // 弾を消す
        }
    }
}
