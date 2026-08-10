using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public float speed = 2f;
    public float resetY = -16f; // 画面外へ出る位置
    public float startY = 16f;  // 上へ戻す位置
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y <= resetY)
        {
            transform.position = new Vector3(transform.position.x,startY,transform.position.z);
        }
    }
}
