using UnityEngine;

public class _BossBulletController : MonoBehaviour
{
    public float speed = 4f;
    private Vector2 direction;

    public void Initialize(Vector2 dir, float bulletSpeed)
    {
        direction = dir.normalized;
        speed = bulletSpeed;

        float angle = Mathf.Atan2(direction.y, direction.x)
                      * Mathf.Rad2Deg - 90f;

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World
        );

        // 画面外に出たら削除
        if (transform.position.x < -5f ||
            transform.position.x > 5f ||
            transform.position.y < -7f ||
            transform.position.y > 7f)
        {
            Destroy(gameObject);
        }
    }
}
