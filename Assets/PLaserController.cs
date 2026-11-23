using UnityEngine;

public class PLaserController : MonoBehaviour
{
    public GameObject LaserPrefab;
    public float Damage = 1f;
    private float damageTimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        /*PlayerController player = FindFirstObjectByType<PlayerController>();
        if (other.CompareTag("Enemy"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();

            if (enemy != null)
            {
                enemy.TakeDamage(10);
            }
        }*/
    }
}
