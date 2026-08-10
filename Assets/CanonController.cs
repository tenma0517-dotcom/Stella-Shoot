using System.Collections;
using UnityEngine;

public class CanonController : MonoBehaviour
{
    int HP = 50;
    public GameObject ScrapPrefab;
    public GameObject ExplosionPrefab;
    public GameObject laserPrefab;
    public GameObject warningPrefab;
    private Transform player;
    public int scoreValue = 500; // 倒したときに加算されるスコア
    public float speed = 0.5f;
    private Rigidbody2D rb;
    public float laserInterval = 3f; // レーザーを撃つ間隔（秒）
    public float warningDuration = 1f; // 警告表示の時間（秒）
    private bool isLaserActive = false; // レーザーがアクティブかどうかのフラグ
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(LaserAttack());
    }
    void FixedUpdate()
    {
        if (player == null) return;
        rb.linearVelocity = Vector2.down * speed;
        if (!isLaserActive) 
        {
            // プレイヤーへの方向
            Vector2 direction = (player.position - transform.position).normalized;
            // プレイヤーの方向を向く
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        }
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
            HP --;
        }
    }
    IEnumerator LaserAttack() 
    {
        while(true)
        {
            yield return new WaitForSeconds(laserInterval - warningDuration);
            // 警告表示
            isLaserActive = true;
            Vector2 direction = (player.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion laserRotation = Quaternion.Euler(0, 0, angle - 90f);
            GameObject warning = Instantiate(warningPrefab, transform.position, laserRotation);
            warning.GetComponent<warningController>().speed = speed;
            yield return new WaitForSeconds(warningDuration);
            Destroy(warning);
            // レーザーを撃つ
            GameObject laser = Instantiate(laserPrefab, transform.position, laserRotation);
            laser.GetComponent<laserController>().speed = speed; // レーザーの速度を設定
            yield return new WaitForSeconds(1f); // レーザーの持続時間
            Destroy(laser);
            isLaserActive = false;
        }
    }
}
