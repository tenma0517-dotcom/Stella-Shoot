using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    float Speed = 10.0f;
    float maxSpeed = 5.0f;
    public int EXP = 0;
    int EXPCap = 100;
    public int Level = 1;
    int MaxLevel = 4;
    private float span = 1f;
    private float delta = 0;
    public int MaxHP = 100;
    public int HP;
    public GameObject TitleButton;
    public GameObject GameOverText;
    public int life = 3; // プレイヤーのライフ数
    public TMPro.TMP_Text lifeText; // ライフ数を表示するテキスト
    private SpriteRenderer spriteRenderer;
    private bool isInvincible = false;
    public float invincibleTime = 2.0f;
    public Slider playerhpslider;
    private bool DebugMode = false; // デバッグモードのフラグ
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.spriteRenderer = GetComponent<SpriteRenderer>();
        if (TitleButton == null)
        {
            GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
            foreach (GameObject obj in allObjects)
            {
                if (obj.name == "TitleButton" && obj.scene.isLoaded)
                {
                    TitleButton = obj;
                    break;
                }
            }
        }
        if (GameOverText == null)
        {
            GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
            foreach (GameObject obj in allObjects)
            {
                if (obj.name == "GameOver" && obj.scene.isLoaded)
                {
                    GameOverText = obj;
                    break;
                }
            }
        }
        // 取得できた場合のみ非表示にする
        if (TitleButton != null)
        {
            TitleButton.SetActive(false);
        }
        if (GameOverText != null)
        {
            GameOverText.SetActive(false);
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
        float x = 0,y=0;
        // 移動可能範囲
    float minX = -2.6f,maxX = 2.6f,minY=-5.0f,maxY=5.0f;
        // Aキー
        if (Keyboard.current.aKey.isPressed)
        {
            x = -1;
        }
        // Dキー
        if (Keyboard.current.dKey.isPressed)
        {
            x = 1;
        }
        // <-キー
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            x = -1;
        }
        // ->キー
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            x = 1;
        }
        // Sキー
        if (Keyboard.current.sKey.isPressed)
        {
            y = -1;
        }
        // Wキー
        if (Keyboard.current.wKey.isPressed)
        {
            y = 1;
        }
        // downキー
        if (Keyboard.current.downArrowKey.isPressed)
        {
            y = -1;
        }

        // upキー
        if (Keyboard.current.upArrowKey.isPressed)
        {
            y = 1;
        }

        // 速度を設定
        rigid2D.linearVelocity = new Vector2(x * Speed, y * Speed);
        Vector2 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
        // レベルアップ
        if (EXP >= EXPCap && Level < MaxLevel)
        {
            EXP -= EXPCap;
            EXPCap *= 2;
            Level++;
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
            if (TitleButton != null)
            {
                TitleButton.SetActive(true);
            }
        }
        /*開発用経験値取得コード
        if (Keyboard.current.semicolonKey.isPressed && this.delta > this.span)
        {
            EXP += EXPCap;
            this.delta = 0;
        }
        */
        //開発用無敵コード
        if (Keyboard.current.enterKey.isPressed&&!DebugMode)
        {
            DebugMode = !DebugMode;
            isInvincible = true;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        //スクラップを取得した場合EXPを獲得
        if (other.CompareTag("Scrap"))
        {
            EXP += 100;
            Destroy(other.gameObject);
        }
        if (!isInvincible)
        {
            //敵の弾に当たった場合HPを減らす
            if (other.CompareTag("EBullet"))
            {
                HP -= 10;
                Destroy(other.gameObject);
            }
            //敵に当たった場合HPを減らす
            if (other.CompareTag("Enemy"))
            {
                HP -= 20;
            }
            playerhpslider.value = HP;
            StartCoroutine(Invincible());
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
