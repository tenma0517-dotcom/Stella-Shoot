using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
public class EnemyGenerator : MonoBehaviour
{
    public GameObject EnemyPrefab;
    public GameObject EnemyPrefab2;
    public GameObject EnemyPrefab3;
    private GameObject Enemy;
    public GameObject ClearText;
    public GameObject ClearButton;
    public GameObject BossPrefab;
    private GameObject Boss;
    public Slider hpslider;
    private float span = 1.0f;
    private float delta = 0;
    private float limit = 0;
    bool isBossSpawned = false;
    private BossController bossHP;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ClearText.SetActive(false);
        ClearButton.SetActive(false);
        hpslider.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //１分後にボスを出現させ、雑魚敵の出現を止める
        if (limit >= 30.0f)
        {
            //ボスを一回だけ出現させる
            if (Boss == null && !isBossSpawned)
            {
                Boss = Instantiate(BossPrefab, new Vector3(0, 4f, 0), Quaternion.identity);
                hpslider.gameObject.SetActive(true);
                bossHP = Boss.GetComponent<BossController>();
                hpslider.maxValue = bossHP.MaxHP;
                hpslider.value = bossHP.HP;
                isBossSpawned = true;
            }
            else if (Boss == null && isBossSpawned)
            {
                //クリア
                ClearText.SetActive(true);
                ClearButton.SetActive(true);
                hpslider.gameObject.SetActive(false);
                Time.timeScale = 0f; // Pause the game
            }
            else if (Boss != null && isBossSpawned) 
            {
                hpslider.value = bossHP.HP;
            }
        }
        else 
        {
            this.limit += Time.deltaTime;
            this.delta += Time.deltaTime;
            float type = Random.Range(0, 3);
            float x = Random.Range(-3f, 3f);
            if (this.limit < 15.0f && this.delta > this.span) 
            {
                this.delta = 0;
                Enemy = Instantiate(EnemyPrefab, new Vector3(x, 5f, 0), Quaternion.identity);
            }
            else if (this.delta > this.span && type >= 0 && type < 1)
            {
                this.delta = 0;
                Enemy = Instantiate(EnemyPrefab, new Vector3(x, 5f, 0), Quaternion.identity);
            }
            else if (this.delta > this.span && type >= 1 && type < 2)
            {
                this.delta = 0;
                Enemy = Instantiate(EnemyPrefab2, new Vector3(x, 5f, 0), Quaternion.identity);
            }
            else if (this.delta > this.span && type >= 2 && type <= 3)
            {
                this.delta = 0;
                Enemy = Instantiate(EnemyPrefab3, new Vector3(x, 5f, 0), Quaternion.identity);
            }
        }
    }
}
