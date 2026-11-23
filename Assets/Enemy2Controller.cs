using UnityEngine;

public class Enemy2Controller : MonoBehaviour
{
    float HP = 10f;
    public GameObject ScrapPrefab;
    public GameObject HealthPrefab;
    public GameObject ExplosionPrefab;
    public float speed = 5f;
    private float timer = 0f;
    public int scoreValue = 200; // 倒したときに加算されるスコア
    private Transform player;
    private Rigidbody2D rb;
    public GameObject EnemyBulletPrefab;
    float damageInterval = 0.1f; // ダメージを受ける間隔（秒）
    float damageTimer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 5f;
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    void FixedUpdate()
    {
        if (player == null) return;

        // プレイヤーへの方向
        Vector2 direction = (player.position - transform.position).normalized;

        // 移動
        if (transform.position.y > 3.5f)
        {
            rb.linearVelocity = Vector2.down * speed;
        }
        else 
        {
            // y座標を3.5に固定
            transform.position = new Vector3(transform.position.x, 3.5f, transform.position.z);
            // 完全に停止
            rb.linearVelocity = Vector2.zero;
            // プレイヤーの方向を向く
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        }
    }
    // Update is called once per frame
    void Update()
    {
        //弾を撃つ
        timer += Time.deltaTime;
        damageTimer += Time.deltaTime;
        if (timer >= 1f) // 1秒ごとに弾を撃つ
        {
            timer = 0f;
            Vector2 dir = (player.position - transform.position).normalized;
            GameObject bullet = Instantiate(EnemyBulletPrefab,transform.position,Quaternion.identity);
            bullet.GetComponent<EBulletController>().SetDirection(dir);
        }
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
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (other.CompareTag("PBullet"))
        {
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
    /*public void laserDamage()
    {
        HP -= Player.power;
    }*/
}
