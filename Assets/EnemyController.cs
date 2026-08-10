using UnityEngine;

public class EnemyController : MonoBehaviour
{
    int HP = 3;
    public GameObject ScrapPrefab;
    public GameObject ExplosionPrefab;
    public float speed = 1f;
    public int scoreValue = 100; // 倒したときに加算されるスコア
    private Transform player;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    void FixedUpdate()
    {
        if (player == null) return;

        // プレイヤーへの方向
        Vector2 direction = (player.position - transform.position).normalized;

        // 移動
        rb.linearVelocity = direction * speed;

        // プレイヤーの方向を向く
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }
    // Update is called once per frame
    void Update()
    {
        if (HP <= 0)
        {
            GameObject Scrap = Instantiate(ScrapPrefab);
            Scrap.transform.position = transform.position;
            ScoreManager.Instance.AddScore(scoreValue);
            Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PBullet"))
        {
            HP -= 1;
        }
    }
}
