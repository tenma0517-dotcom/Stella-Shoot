using UnityEngine;

public class _BHBulletController : MonoBehaviour
{
    [Header("弾の設定")]
    public float speed = 3f;
    public float turnSpeed = 120f;
    public float lifeTime = 8f;

    private Transform target;
    private Vector2 direction;
    private bool initialized = false;

    public void Initialize(Transform player)
    {
        target = player;

        if (target == null)
        {
            Debug.LogError("追尾弾：プレイヤーが設定されていません！");
            direction = Vector2.down;
            return;
        }

        // 発射時点でプレイヤーの方向を向く
        direction = ((Vector2)target.position -
                     (Vector2)transform.position).normalized;

        initialized = true;

        Debug.Log("追尾弾初期化成功： " + target.name);

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (!initialized)
            return;

        if (target != null)
        {
            Vector2 toPlayer =
                (Vector2)target.position -
                (Vector2)transform.position;

            if (toPlayer.sqrMagnitude > 0.001f)
            {
                Vector2 targetDirection = toPlayer.normalized;

                float angle = Vector2.SignedAngle(
                    direction,
                    targetDirection
                );

                float maxAngle =
                    turnSpeed * Time.deltaTime;

                angle = Mathf.Clamp(
                    angle,
                    -maxAngle,
                    maxAngle
                );

                direction =
                    (Quaternion.Euler(0f, 0f, angle)
                    * direction).normalized;
            }
        }

        // 移動
        transform.position +=
            (Vector3)(direction * speed * Time.deltaTime);

        // 進行方向に画像を向ける
        float angleZ =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg - 90f;

        transform.rotation =
            Quaternion.Euler(0f, 0f, angleZ);

        // 画面外で削除
        if (transform.position.y < -7f ||
            transform.position.y > 7f ||
            Mathf.Abs(transform.position.x) > 5f)
        {
            Destroy(gameObject);
        }
    }
}