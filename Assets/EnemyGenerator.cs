using UnityEngine;
using UnityEngine.InputSystem;
public class EnemyGenerator : MonoBehaviour
{
    public GameObject EnemyPrefab;
    public GameObject EnemyPrefab2;
    public GameObject EnemyPrefab3;
    private GameObject Enemy;

    public GameObject BossPrefab;
    private GameObject Boss;

    private float span = 1.0f;
    private float delta = 0;
    private float limit = 0;
    bool isBossSpawned = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //１分後にボスを出現させ、雑魚敵の出現を止める
        if (limit >= 40.0f)
        {
            //ボスを一回だけ出現させる
            if (Boss == null && !isBossSpawned)
            {
                Boss = Instantiate(BossPrefab, new Vector3(0, 3f, 0), Quaternion.identity);
                isBossSpawned = true;
            }
        }
        else 
        {
            this.limit += Time.deltaTime;
            this.delta += Time.deltaTime;
            float type = Random.Range(0, 3);
            float x = Random.Range(-3f, 3f);
            if (this.limit < 20.0f && this.delta > this.span) 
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
