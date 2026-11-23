using UnityEngine;
using System.Collections;
public class _BossBulletGenerator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Prefab")]
    public GameObject BulletPrefab;
    public GameObject HomingBulletPrefab;
    public GameObject LaserPrefab;
    public GameObject WarningPrefab;
    [Header("Target")]
    public Transform Player;

    [Header("Bullet Settings")]
    public float BulletSpeed = 4f;

    [Header("Laser Settings")]
    public float LaserWarningTime = 1.5f;
    public float LaserAttackTime = 0.8f;
    public float LaserWidth = 1f;
    public float LaserLength = 12f;

    void Start()
    {
        if (Player == null)
        {
            PlayerController player =
                FindFirstObjectByType<PlayerController>();

            if (player != null)
            {
                Player = player.transform;
            }
        }

        if (Player == null)
        {
            Debug.LogError("BossBulletGenerator：Playerが見つかりません！");
        }
    }
    // プレイヤーの方向を取得
    Vector2 GetPlayerDirection(Vector3 origin)
    {
        if (Player == null) return Vector2.down;

        return ((Vector2)Player.position -
                (Vector2)origin).normalized;
    }

    // 通常弾を生成
    void SpawnBullet(Vector2 direction)
    {
        GameObject bullet = Instantiate(
            BulletPrefab,
            transform.position,
            Quaternion.identity
        );

        bullet.GetComponent<_BossBulletController>()
              .Initialize(direction, BulletSpeed);
    }

    // 角度を付けて発射
    Vector2 RotateDirection(Vector2 direction, float angle)
    {
        return Quaternion.Euler(0, 0, angle) * direction;
    }

    // =================================
    // ① 扇状拡散弾
    // =================================

    public void FanShot()
    {
        StartCoroutine(FanShotRoutine());
    }

    IEnumerator FanShotRoutine()
    {
        for (int n = 0; n < 3; n++)
        {
            Vector2 direction =
                GetPlayerDirection(transform.position);

            int count = 9;
            float spread = 60f;

            for (int i = 0; i < count; i++)
            {
                float angle =
                    -spread / 2f +
                    spread / (count - 1) * i;

                SpawnBullet(
                    RotateDirection(direction, angle)
                );
            }

            yield return new WaitForSeconds(0.7f);
        }
    }

    // =================================
    // ② 円形全方位弾
    // =================================

    public void CircleShot()
    {
        StartCoroutine(CircleShotRoutine());
    }

    IEnumerator CircleShotRoutine()
    {
        float rotation = 0f;

        for (int n = 0; n < 4; n++)
        {
            int count = 20;

            for (int i = 0; i < count; i++)
            {
                float angle =
                    360f / count * i + rotation;

                Vector2 direction =
                    new Vector2(
                        Mathf.Cos(angle * Mathf.Deg2Rad),
                        Mathf.Sin(angle * Mathf.Deg2Rad)
                    );

                SpawnBullet(direction);
            }

            rotation += 15f;

            yield return new WaitForSeconds(0.5f);
        }
    }

    // =================================
    // ③ 狙い撃ち3連射
    // =================================

    public void AimShot()
    {
        StartCoroutine(AimShotRoutine());
    }

    IEnumerator AimShotRoutine()
    {
        for (int n = 0; n < 3; n++)
        {
            Vector2 direction =
                GetPlayerDirection(transform.position);

            SpawnBullet(RotateDirection(direction, -15f));
            SpawnBullet(direction);
            SpawnBullet(RotateDirection(direction, 15f));

            yield return new WaitForSeconds(0.5f);
        }
    }

    // =================================
    // ④ レーザー攻撃
    // =================================

    public void LaserAttack()
    {
        if (LaserPrefab == null || WarningPrefab == null)
            return;

        // 左側
        Vector3 leftPosition = transform.position
            + new Vector3(-1f, 0f, 0f);

        // 右側
        Vector3 rightPosition = transform.position
            + new Vector3(1f, 0f, 0f);

        StartCoroutine(LaserAttackRoutine(leftPosition));
        StartCoroutine(LaserAttackRoutine(rightPosition));
    }

    IEnumerator LaserAttackRoutine(Vector3 position)
    {
        // 警告線を生成
        GameObject warning = Instantiate(
            WarningPrefab,
            position,
            Quaternion.identity
        );

        // 1秒間警告
        yield return new WaitForSeconds(1f);

        // 警告線を削除
        Destroy(warning);

        // レーザー生成
        GameObject laser = Instantiate(
            LaserPrefab,
            position,
            Quaternion.identity
        );

        _BossLaserController script =
            laser.GetComponent<_BossLaserController>();

        if (script != null)
        {
            script.Fire(
                Vector2.down,
                1.5f   // 攻撃時間
            );
        }
    }

    // =================================
    // ⑤ 左右から挟み込む弾幕
    // =================================

    public void SideAttack()
    {
        StartCoroutine(SideAttackRoutine());
    }

    IEnumerator SideAttackRoutine()
    {
        for (int n = 0; n < 5; n++)
        {
            for (int i = 0; i < 2; i++)
            {
                Vector3 position = new Vector3(
                    i == 0 ? -2.8f : 2.8f,
                    transform.position.y,
                    0
                );

                GameObject bullet = Instantiate(
                    BulletPrefab,
                    position,
                    Quaternion.identity
                );

                Vector2 direction =
                    i == 0
                    ? new Vector2(0.7f, -0.7f)
                    : new Vector2(-0.7f, -0.7f);

                bullet.GetComponent<_BossBulletController>()
                      .Initialize(direction, BulletSpeed);
            }

            yield return new WaitForSeconds(0.3f);
        }
    }

    // =================================
    // ⑥ 追尾弾
    // =================================

    public void HomingShot()
    {
        StartCoroutine(HomingShotRoutine());
    }

    IEnumerator HomingShotRoutine()
    {
        for (int i = 0; i < 5; i++)
        {
            if (Player == null)
            {
                Debug.LogError("追尾弾発射失敗：Playerがnullです");
                yield break;
            }

            GameObject bullet = Instantiate(
                HomingBulletPrefab,
                transform.position,
                Quaternion.identity
            );

            _BHBulletController script =
                bullet.GetComponent<_BHBulletController>();

            if (script != null)
            {
                script.Initialize(Player);
            }
            else
            {
                Debug.LogError(
                    "Prefabに_BHBulletControllerがありません"
                );
            }

            yield return new WaitForSeconds(0.4f);
        }
    }

    // =================================
    // ⑦ 螺旋弾幕
    // =================================

    public void SpiralShot()
    {
        StartCoroutine(SpiralShotRoutine());
    }

    IEnumerator SpiralShotRoutine()
    {
        float angle = 0f;

        for (int n = 0; n < 40; n++)
        {
            for (int i = 0; i < 2; i++)
            {
                float currentAngle = angle + i * 180f;

                Vector2 direction = new Vector2(
                    Mathf.Cos(currentAngle * Mathf.Deg2Rad),
                    Mathf.Sin(currentAngle * Mathf.Deg2Rad)
                );

                SpawnBullet(direction);
            }

            angle += 12f;

            yield return new WaitForSeconds(0.08f);
        }
    }
}
