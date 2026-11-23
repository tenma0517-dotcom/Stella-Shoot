using UnityEngine;

public class BulletController : MonoBehaviour
{
    public Vector2 direction = Vector2.up;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //弾速
        transform.Translate(0, 0.2f, 0);

        //画面外に出たら消す
        if (transform.position.y > 6f ||
            transform.position.y < -6f ||
            transform.position.x > 2.7f ||
            transform.position.x < -2.7f)
        {
            Destroy(gameObject);
        }

    }
    //当たった対象のtagが"Enemy"だった場合消す
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(gameObject); // 弾を消す
        }
    }
}
