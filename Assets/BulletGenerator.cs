using UnityEngine;
using UnityEngine.InputSystem;
public class BulletGenerator : MonoBehaviour
{
    public GameObject BulletPrefab;
    private float span = 0.05f;
    private float delta = 0;
    public PlayerController player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.delta += Time.deltaTime;
        //スペースキーを押しているかつ、span秒以上の時間が経過しているときに弾を生成する
        if (this.delta > this.span && Keyboard.current.spaceKey.isPressed) 
        {
            int level = player.Level;

            if (level == 1)
            {
                SpawnBullet(0,0);
            }
            else if (level == 2)
            {
                SpawnBullet(0, -0.15f);
                SpawnBullet(0, 0.15f);
            }
            else if (level == 3)
            {
                SpawnBullet(10, -0.2f);
                SpawnBullet(0, 0);
                SpawnBullet(-10, 0.2f);
            }
            else if (level >= 4)
            {
                SpawnBullet(20, -0.3f);
                SpawnBullet(10, -0.15f);
                SpawnBullet(0, 0);
                SpawnBullet(-10, 0.15f);
                SpawnBullet(-20, 0.3f);
            }
            this.delta = 0;
        }
    }
    void SpawnBullet(float angle, float xOffset = 0)
    {
        GameObject bullet = Instantiate(BulletPrefab);
        bullet.transform.position =
        transform.position + new Vector3(xOffset, 0, 0);

        Vector2 dir =
            Quaternion.Euler(0, 0, angle) * Vector2.up;

        bullet.GetComponent<BulletController>().direction = dir;
        // 弾を進行方向へ向ける
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
