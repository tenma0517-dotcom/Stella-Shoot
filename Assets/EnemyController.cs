using UnityEngine;

public class EnemyController : MonoBehaviour
{
    float HP = 3f;
    public GameObject ScrapPrefab;
    public GameObject ExplosionPrefab;
    public GameObject HealthPrefab;
    public float speed = 1f;
    public int scoreValue = 100; // 倒したときに加算されるスコア
    private Transform player;
    private Rigidbody2D rb;
    float damageInterval = 0.1f; // ダメージを受ける間隔（秒）
    private float damageTimer = 0f;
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
        damageTimer += Time.deltaTime;
    }
    // Update is called once per frame
    void Update()
    {
        if (HP <= 0)
        {
            float dropChance = Random.Range(0f, 2f);
            if (dropChance < 1f)
            {
                GameObject Scrap = Instantiate(ScrapPrefab);
                Scrap.transform.position = transform.position;
            }
            else if (dropChance >= 1f)
            {
                GameObject Health = Instantiate(HealthPrefab);
                Health.transform.position = transform.position;
            }
            ScoreManager.Instance.AddScore(scoreValue);
            Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (other.CompareTag("PBullet"))
        {
            //弾のダメージを参照
            HP -= player.power;
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (other.CompareTag("Plaser"))
        {
            Debug.Log("レーザー判定成功！");
            if (player == null) return;
            if (damageTimer >= damageInterval)
            {
                HP -= player.power;
                damageTimer = 0f;
            }
        }
    }
}
