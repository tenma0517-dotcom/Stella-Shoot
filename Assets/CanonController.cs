using System.Collections;
using UnityEngine;

public class CanonController : MonoBehaviour
{
    float HP = 50f;
    public GameObject ScrapPrefab;
    public GameObject HealthPrefab;
    public GameObject ExplosionPrefab;
    public GameObject laserPrefab;
    public GameObject warningPrefab;
    private Transform player;
    public int scoreValue = 500; // 倒したときに加算されるスコア
    public float speed = 0.5f;
    private Rigidbody2D rb;
    public float laserInterval = 3f; // レーザーを撃つ間隔（秒）
    private bool isLaserActive = false; // レーザーがアクティブかどうかのフラグ
    public float laserDuration = 1f; // レーザーの持続時間（秒）
    public float warningDuration = 1f; // 警告表示の持続時間（秒）
    private GameObject currentWarning;
    private GameObject currentLaser;
    private Coroutine laserCoroutine;
    float damageInterval = 0.1f; // ダメージを受ける間隔（秒）
    float damageTimer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        laserCoroutine = StartCoroutine(LaserAttack());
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
        damageTimer += Time.deltaTime;
        if (HP <= 0)
        {
            GameObject Scrap = Instantiate(ScrapPrefab);
            GameObject Health = Instantiate(HealthPrefab);
            Scrap.transform.position = transform.position;
            Health.transform.position = transform.position;
            ScoreManager.Instance.AddScore(scoreValue);
            Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            //もし予告線があれば消す
            if (currentWarning != null)
            {
                Destroy(currentWarning);
            }
            //もしレーザーがあれば消す
            if (currentLaser != null)
            {
                Destroy(currentLaser);
            }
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
    IEnumerator LaserAttack() 
    {
        while(true)
        {
            yield return new WaitForSeconds(laserInterval - warningDuration);
            // 警告表示
            float warningLength = 16f; // 警告線の長さ
            isLaserActive = true;
            Vector2 direction = (player.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion laserRotation = Quaternion.Euler(0, 0, angle - 90f);
            Vector3 warningOffset = laserRotation * Vector3.up * warningLength / 2f; // 警告線のオフセット
            currentWarning = Instantiate(warningPrefab, transform.position + warningOffset, laserRotation);
            currentWarning.GetComponent<warningController>().speed = speed;
            yield return new WaitForSeconds(warningDuration);
            // レーザーを撃つ
            currentLaser = Instantiate(laserPrefab, transform.position, laserRotation);
            currentLaser.GetComponent<laserController>().speed = speed; // レーザーの速度を設定
            yield return new WaitForSeconds(laserDuration);
            isLaserActive = false;
        }
    }
}
