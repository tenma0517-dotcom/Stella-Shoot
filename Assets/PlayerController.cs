using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    public float Speed = 10.0f;
    float maxSpeed = 20.0f;

    public float EXP = 0.0f;
    float EXPCap = 100.0f;

    public int Level = 1;
    public int BulletLevel = 1;
    int MaxBulletLevel = 4;
    public int MissileLevel = 0;
    int MaxMissileLevel = 4;
    public int LaserLevel = 0;
    int MaxLaserLevel = 4;
    public int PowerLevel = 0;
    int MaxPowerLevel = 4;
    public int SpeedLevel = 0;
    int MaxSpeedLevel = 4;
    int MaxLevel = 10;

    public float power = 1.0f;
    private float span = 1f;
    private float delta = 0;

    public int MaxHP = 100;
    public int HP;

    public GameObject ExitButton;
    public GameObject GameOverText;
    public GameObject RetryButton;

    private bool isGameEnded = false;
    public int life = 3; // プレイヤーのライフ数
    public TMPro.TMP_Text lifeText; // ライフ数を表示するテキスト
    private SpriteRenderer spriteRenderer;
    private bool isInvincible = false;
    public float invincibleTime = 2.0f;
    public Slider playerhpslider;

    private bool DebugMode = false; // デバッグモードのフラグ

    public LevelupController levelupController;

    float minX = -2.6f, maxX = 2.6f, minY = -5.0f, maxY = 5.0f;
    public float acceleration = 80f;
    public float deceleration = 150f;
    private bool isMouseControl = false;
    private bool isPointerControl = false;
    private Vector2 mouseTarget;
    private Vector2 pointerTarget;
    public float mouseFollowSpeed = 50f;
    private Vector2 moveInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f; // ゲームを再開
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.spriteRenderer = GetComponent<SpriteRenderer>();
        // 取得できた場合のみ非表示にする
        if (ExitButton != null)
        {
            ExitButton.SetActive(false);
        }
        if (GameOverText != null)
        {
            GameOverText.SetActive(false);
        }
        if (RetryButton != null)
        {
            RetryButton.SetActive(false);
        }
        // ライフ数を初期化して表示
        life = 3;
        HP = MaxHP;
        playerhpslider.maxValue = MaxHP;
        playerhpslider.value = HP;
        UpdateLifeUI();
    }
    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f)
        {
            moveInput = Vector2.zero;
            isPointerControl = false;
            return;
        }
        float x = 0;
        float y = 0;

        // キーボード入力
        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            x = -1;
        }

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            x = 1;
        }

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
        {
            y = -1;
        }

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            y = 1;
        }

        // マウスまたはスマートフォンのタッチ操作
        if (TryGetPointerPosition(out Vector2 screenPosition))
        {
            isPointerControl = true;
            Camera cam = Camera.main;

            if (cam != null)
            {
                float distance = Mathf.Abs(cam.transform.position.z - transform.position.z);
                Vector3 screenPoint = new Vector3(screenPosition.x, screenPosition.y, distance);
                Vector3 worldPosition = cam.ScreenToWorldPoint(screenPoint);

                pointerTarget = new Vector2(
                    Mathf.Clamp(worldPosition.x, minX, maxX),
                    Mathf.Clamp(worldPosition.y, minY, maxY)
                );
            }
        }
        else
        {
            isPointerControl = false;
            moveInput = new Vector2(x, y) * Speed;
        }
        // レベルアップ
        if (EXP >= EXPCap && Level < MaxLevel)
        {
            EXP -= EXPCap;
            EXPCap += 100;
            Level++;
            Time.timeScale = 0f; // ゲームを一時停止
            levelupController.ShowLevelUpPanel();
        }
        this.delta += Time.deltaTime;
        if(HP <= 0)
        {
            life--;
            HP = MaxHP; // HPをリセット
            playerhpslider.value = HP; // HPスライダーをリセット
            UpdateLifeUI(); // ライフ数のUIを更新
        }
        if (life <= 0)
        {
            if (GameOverText != null)
            {
                GameOverText.SetActive(true);
            }
            if (ExitButton != null)
            {
                ExitButton.SetActive(true);
            }
            if (RetryButton != null)
            {
                RetryButton.SetActive(true);
            }
            Time.timeScale = 0f; // Pause the game
        }
    }
    // マウス左ボタンまたはタッチが押されている間の座標を取得
    bool TryGetPointerPosition(out Vector2 screenPosition)
    {
        screenPosition = Vector2.zero;

        // スマートフォン・タブレット
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.isPressed)
        {
            screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }

        // PC
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            screenPosition = Mouse.current.position.ReadValue();
            return true;
        }

        return false;
    }
    void FixedUpdate()
    {
        Vector2 pos = rigid2D.position;
        if (isPointerControl)
        {
            pos = Vector2.MoveTowards(
                pos,
                pointerTarget,
                mouseFollowSpeed * Time.fixedDeltaTime
            );
            rigid2D.linearVelocity = Vector2.zero;
        }
        else
        {
            Vector2 velocity = moveInput;

            if (velocity.magnitude > maxSpeed)
                velocity = velocity.normalized * maxSpeed;

            rigid2D.linearVelocity = Vector2.Lerp(
                rigid2D.linearVelocity,
                velocity,
                0.2f
            );

            pos += rigid2D.linearVelocity * Time.fixedDeltaTime;
        }
        // 移動範囲の制限
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        rigid2D.MovePosition(pos);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        
        //スクラップを取得した場合EXPを獲得
        if (other.CompareTag("Scrap"))
        {
            //取得したスクラップのEXP値を加算
            int Value = other.GetComponent<ScrapController>().value;
            EXP += Value;
            ScoreManager.Instance.AddScore(Value);
            Destroy(other.gameObject);
        }
        // ヒールアイテムを取得した場合
        if (other.CompareTag("Heal"))
        {
            HP += other.GetComponent<HealController>().healAmount;
            HP = Mathf.Min(HP, MaxHP); // HPが最大値を超えないようにする
            playerhpslider.value = HP;
            Destroy(other.gameObject);
        }
        if (!isInvincible)
        {
            //敵の弾に当たった場合HPを減らす
            if (other.CompareTag("EBullet"))
            {
                HP -= 10;
                Destroy(other.gameObject);
                playerhpslider.value = HP;
                StartCoroutine(Invincible());
            }
            //敵に当たった場合HPを減らす
            if (other.CompareTag("Enemy"))
            {
                HP -= 20;
                playerhpslider.value = HP;
                StartCoroutine(Invincible());
            }
            if(other.CompareTag("ELaser"))
            {
                HP -= 20;
                playerhpslider.value = HP;
                StartCoroutine(Invincible());
            }
        }
        else
        {
            //無敵状態の時は敵の弾に当たってもHPを減らさない
            if (other.CompareTag("EBullet"))
            {
                Destroy(other.gameObject);
            }
        }
    }
    void UpdateLifeUI()
    {
        lifeText.text = '×' + life.ToString();
    }
    IEnumerator Invincible()
    {
        isInvincible = true;
        float timer = 0f;
        while (timer < invincibleTime)
        {
            timer += 0.1f;
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.05f);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.05f);
        }
        spriteRenderer.enabled = true;
        isInvincible = false;
    }
}
