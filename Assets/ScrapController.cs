using UnityEngine;

public class ScrapController : MonoBehaviour
{
    public int value = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, 0.02f, 0);
        //画面外に出たら消す
        if (transform.position.y > 6f ||
            transform.position.y < -6f ||
            transform.position.x > 2.7f ||
            transform.position.x < -2.7f)
        {
            Destroy(gameObject);
        }
    }
}
