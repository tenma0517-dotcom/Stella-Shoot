using UnityEngine;
using System.Collections;

public class _BossLaserController : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private CapsuleCollider2D laserCollider;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        laserCollider = GetComponent<CapsuleCollider2D>();

        laserCollider.isTrigger = true;
        laserCollider.enabled = false;
    }

    public void Fire(
        Vector2 direction,float attackTime,float length=1f)
    {
        StartCoroutine(LaserRoutine(
            direction,
            attackTime,
            length
        ));
    }

    IEnumerator LaserRoutine(
        Vector2 direction,
        float attackTime,
        float length)
    {
        direction.Normalize();

        // 位置設定
        transform.position +=
            (Vector3)(direction * length / 2f);

        // 向きを設定
        transform.rotation =
            Quaternion.FromToRotation(Vector3.up, direction);

        // サイズ設定

        // レーザー発射
        laserCollider.enabled = true;

        // 攻撃時間
        yield return new WaitForSeconds(attackTime);

        // 消滅
        Destroy(gameObject);
    }
}