using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class BossController : MonoBehaviour
{
    public float MaxHP = 2000;
    public float HP;
    public Slider hpslider;

    private Rigidbody2D rb;

    float speed = 4f;
    public float moveRange = 2.5f;
    private float moveDirection = 1f;

    public _BossBulletGenerator attackGenerator;
    public int scoreValue = 5000; // 倒したときに加算されるスコア

    float damageInterval = 0.1f; // ダメージを受ける間隔（秒）
    float damageTimer = 0f;

    public float invincibleTime = 2f;
    public float blinkInterval = 0.2f;

    private int currentPhase = 1;
    private bool isInvincible = false;
    private bool isCleared = false;
    private bool isChangingPhase = false;

    private SpriteRenderer[] spriteRenderers;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HP = MaxHP;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        if (attackGenerator == null)
        {
            attackGenerator =
                GetComponent<_BossBulletGenerator>();
        }
        StartCoroutine(AttackRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        //ボスを左右に動かす
        if (currentPhase == 1)
        {
            MoveBoss();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }

        CheckPhase();
        damageTimer += Time.deltaTime;
    }
    void MoveBoss()
    {
        rb.linearVelocity =
            new Vector2(speed * moveDirection, 0f);

        if (transform.position.x >= moveRange)
        {
            moveDirection = -1f;
        }
        else if (transform.position.x <= -moveRange)
        {
            moveDirection = 1f;
        }
    }
    void CheckPhase()
    {
        if (isChangingPhase) return;
        float hpRate = HP / MaxHP;
        if (currentPhase == 1 && hpRate <= 0.75f)
        {
            ChangePhase(2);
        }
        else if (currentPhase == 2 && hpRate <= 0.5f)
        {
            ChangePhase(3);
        }
        else if (currentPhase == 3 && hpRate <= 0.25f)
        {
            ChangePhase(4);
        }
    }
    IEnumerator AttackRoutine()
    {
        while (!isCleared)
        {
            if (isChangingPhase)
            {
                yield return null;
                continue;
            }

            if (attackGenerator != null)
            {
                switch (currentPhase)
                {
                    // 第1形態
                    case 1:
                        attackGenerator.FanShot();
                        attackGenerator.AimShot();
                        yield return new WaitForSeconds(4f);
                        break;

                    // 第2形態
                    case 2:
                        attackGenerator.HomingShot();
                        attackGenerator.LaserAttack();
                        yield return new WaitForSeconds(4f);
                        break;

                    // 第3形態
                    case 3:
                        attackGenerator.CircleShot();
                        attackGenerator.HomingShot();
                        yield return new WaitForSeconds(4f);
                        break;

                    // 第4形態
                    case 4:
                        attackGenerator.SpiralShot();
                        attackGenerator.SideAttack();
                        yield return new WaitForSeconds(4f);
                        break;
                }
            }

            yield return null;
        }
    }
    void ChangePhase(int newPhase)
    {
        currentPhase = newPhase;
        isChangingPhase = true;
        isInvincible = true;
        // 攻撃停止
        if (attackGenerator != null)
        {
            attackGenerator.StopAllCoroutines();
        }
        StartCoroutine(PhaseChangeRoutine(newPhase));
    }
    IEnumerator PhaseChangeRoutine(int newPhase)
    {
        rb.linearVelocity = Vector2.zero;

        // 第2形態では中央へ移動
        if (newPhase == 2)
        {
            yield return StartCoroutine(
                MoveToCenter()
            );
        }

        // 2秒間点滅
        float elapsed = 0f;

        while (elapsed < invincibleTime)
        {
            SetSpriteVisible(false);

            yield return new WaitForSeconds(
                blinkInterval / 2f
            );

            SetSpriteVisible(true);

            yield return new WaitForSeconds(
                blinkInterval / 2f
            );

            elapsed += blinkInterval;
        }

        SetSpriteVisible(true);

        isInvincible = false;
        isChangingPhase = false;

        Debug.Log("Boss Phase " + currentPhase);

        // 新しい形態の攻撃開始
    }
    IEnumerator MoveToCenter()
    {
        Vector3 targetPosition = new Vector3(
            0f,
            transform.position.y,
            transform.position.z
        );

        float moveSpeed = 3f;

        while (Vector3.Distance(
            transform.position,
            targetPosition
        ) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;
    }
    void SetSpriteVisible(bool visible)
    {
        foreach (SpriteRenderer sr in spriteRenderers)
        {
            if (sr != null)
            {
                sr.enabled = visible;
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (isInvincible || isChangingPhase || isCleared)return;
        PlayerController player = FindFirstObjectByType<PlayerController>();

        if (other.CompareTag("PBullet"))
        {
            HP -= player.power;
        }
        if (HP <= 0 && !isCleared)
        {
            ScoreManager.Instance.AddScore(scoreValue);
            isCleared = true;
            Destroy(gameObject);
        }
        CheckPhase();
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (isInvincible || isChangingPhase || isCleared)return;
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
        if (HP <= 0 && !isCleared)
        {
            ScoreManager.Instance.AddScore(scoreValue);
            isCleared = true;
            Destroy(gameObject);
        }
        CheckPhase();
    }
}
