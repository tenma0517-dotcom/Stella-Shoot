using UnityEngine;

public class KakasiController : MonoBehaviour
{
    int HP = 100;
    public GameObject ScrapPrefab;
    public float radius = 2.0f;      // 半径
    public float speed = 1.0f;       // 回転速度(rad/s)
    private Vector3 center;          // 円の中心
    private float angle = 0.0f;
    public GameObject EBulletPrefab;

    private float fireInterval = 1.0f;
    private float timer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        center = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        angle += speed * Time.deltaTime;
        timer += Time.deltaTime;

        if (timer >= fireInterval)
        {
            timer = 0f;
            Fire();
        }
        transform.position = center + new Vector3(Mathf.Cos(angle) * radius,Mathf.Sin(angle) * radius,0);
        if (HP <= 0)
        {
            GameObject Scrap = Instantiate(ScrapPrefab);
            Scrap.transform.position = transform.position;
            Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PBullet"))
        {
            HP -= 1;
            Debug.Log(HP);
        }
    }
    void Fire()
    {
        Vector2[] directions = {Vector2.up,Vector2.down,Vector2.left,Vector2.right};

        foreach (Vector2 dir in directions)
        {
            GameObject bullet = Instantiate(EBulletPrefab, transform.position, Quaternion.identity);
            bullet.GetComponent<EBulletController>().SetDirection(dir);
        }
    }
}
