using UnityEngine;

public class warningController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = Vector2.down * speed;
        //1秒後に消える
        Destroy(gameObject, 1f);
    }
}
