using UnityEngine;
using UnityEngine.UI;
public class BossController : MonoBehaviour
{
    public int MaxHP = 800;
    public int HP;
    private Rigidbody2D rb;
    float speed = 0.02f;
    public GameObject EBulletPrefab;
    private float fireInterval = 1.0f;
    private float timer = 0f;
    public int scoreValue = 5000; // 倒したときに加算されるスコア
    public GameObject ClearText;
    public GameObject TitleButton;
    public Slider hpslider;
    bool isCleared = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HP = MaxHP;
        rb = GetComponent<Rigidbody2D>();
        
        if (ClearText == null)
        {
            GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
            foreach (GameObject obj in allObjects)
            {
                if (obj.name == "GameClear" && obj.scene.isLoaded)
                {
                    ClearText = obj;
                    break;
                }
            }
        }
        if(TitleButton == null)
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
        if(hpslider == null)
        {
            Slider[] allObjects = Resources.FindObjectsOfTypeAll<Slider>();
            foreach (Slider obj in allObjects)
            {
                if (obj.name == "BossHPBar" && obj.gameObject.scene.isLoaded)
                {
                    hpslider = obj;
                    break;
                }
            }
        }
        // 取得できた場合のみ非表示にする
        if (ClearText != null)
        {
            ClearText.SetActive(false);
        }
        if(TitleButton != null)
        {
            TitleButton.SetActive(false);
        }
        if (hpslider != null)
        {
            hpslider.gameObject.SetActive(true);
            hpslider.maxValue = MaxHP;
            hpslider.value = HP;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //ボスを左右に動かす
        transform.Translate(speed, 0, 0);
        if(transform.position.x > 2.5f || transform.position.x < -2.5f)
        {
            speed = -speed;
        }
        //弾を撃つ
        timer += Time.deltaTime;
        if (timer >= fireInterval)
        {
            timer = 0f;
            Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

            foreach (Vector2 dir in directions)
            {
                GameObject bullet = Instantiate(EBulletPrefab, transform.position, Quaternion.identity);
                bullet.GetComponent<EBulletController>().SetDirection(dir);
            }
        }
        //倒された場合ゲームクリア
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PBullet"))
        {
            Damage(1);
        }
    }
    public void Damage(int damage)
    {
        HP -= damage;
        hpslider.value = HP;
        if (HP <= 0 && !isCleared)
        {
            ScoreManager.Instance.AddScore(scoreValue);
            isCleared = true;
            ClearText.SetActive(true);
            TitleButton.SetActive(true);
            hpslider.gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
