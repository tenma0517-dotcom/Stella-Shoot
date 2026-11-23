using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
public class BulletGenerator : MonoBehaviour
{
    public GameObject BulletPrefab;
    public GameObject MissilePrefab;
    public GameObject LaserPrefab;
    private GameObject currentLaser;

    private float span = 0.05f;
    private float Bulletspan = 0.05f;
    private float Missilespan = 0.2f;
    private float Laserspan = 0.1f;

    private float delta = 0;
    private float Bulletdelta = 0;
    private float Missiledelta = 0;
    private float Lasersdelta = 0;

    public PlayerController player;
    private List<GameObject> Lasers = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f) 
        {
            return;
        }
        this.delta += Time.deltaTime;
        this.Bulletdelta += Time.deltaTime;
        this.Missiledelta += Time.deltaTime;
        this.Lasersdelta += Time.deltaTime;
        this.Missilespan = 0.2f - player.MissileLevel * 0.02f; // ミサイルの発射間隔をレベルに応じて調整

        bool fireHeld = IsFireHeld();
        //スペースキーを押しているかつ、span秒以上の時間が経過しているときまたは左ドラッグ中に弾を生成する
        if (this.Bulletdelta > this.Bulletspan && fireHeld)
        {
            int level = player.BulletLevel;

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
            this.Bulletdelta = 0;
        }
        if (this.Missiledelta > this.Missilespan && fireHeld)
        {
            int level = player.MissileLevel;
            if (level >= 1) 
            {
                SpawnMissile(0, -0.4f);
                SpawnMissile(0, 0.4f);
            }
            this.Missiledelta = 0;
        }
        if (fireHeld)
        {
            int level = player.LaserLevel;
            if (Lasers.Count == 0)
            {
                if (level == 1)
                {
                    SpawnLaser(180, -0.3f);
                    SpawnLaser(180, 0.5f);
                }
                else if (level == 2)
                {
                    SpawnLaser(180, -0.3f);
                    SpawnLaser(180, 0.5f);
                }
                else if (level == 3)
                {
                    SpawnLaser(180, -0.3f);
                    SpawnLaser(180, 0.5f);
                }
                else if (level >= 4)
                {
                    SpawnLaser(180, -0.3f);
                    SpawnLaser(180, 0.5f);
                }
            }
        }
        else
        {
            foreach (GameObject laser in Lasers)
            {
                if (laser != null)
                {
                    Destroy(laser);
                }
            }
            Lasers.Clear();
        }

    }
    bool IsFireHeld()
    {
        // スマホ・タブレットのタッチ
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.isPressed)
        {
            return true;
        }

        // PCのキーボード
        if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
            return true;

        // PCのマウス
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            return true;

        return false;
    }
    void SpawnBullet(float angle, float xOffset = 0)
    {
        GameObject bullet = Instantiate(BulletPrefab);
        bullet.transform.position = transform.position + new Vector3(xOffset, 0, 0);
        // 弾を進行方向へ向ける
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    void SpawnMissile(float angle, float xOffset = 0)
    {
        GameObject missile = Instantiate(MissilePrefab);
        missile.transform.position = transform.position + new Vector3(xOffset, 0, 0);
        // 弾を進行方向へ向ける
        missile.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    void SpawnLaser(float angle, float xOffset = 0)
    {
        GameObject laser = Instantiate(LaserPrefab);

        // Playerの子にする
        laser.transform.SetParent(transform, false);

        // Playerからの相対位置
        laser.transform.localPosition = new Vector3(xOffset, 9f, 1);

        // Playerからの相対回転
        laser.transform.localRotation = Quaternion.Euler(0, 0, angle);

        // レーザーサイズ
        float scale = 1.0f + player.LaserLevel * 0.5f;
        laser.transform.localScale = new Vector3(scale, 3, 1);

        Lasers.Add(laser);
    }
}
