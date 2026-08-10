using UnityEngine;
using UnityEngine.InputSystem;
public class KakasiGenerator : MonoBehaviour
{
    public GameObject KakasiPrefab;
    private GameObject Kakasi;
    private float span = 1.0f;
    private float delta = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update() 
    {
        this.delta += Time.deltaTime;
        //シフトキーを押しているときにカカシを生成する
        if (this.delta > this.span && Keyboard.current.shiftKey.isPressed && Kakasi == null)
        {
            this.delta = 0;
            Kakasi = Instantiate(KakasiPrefab, Vector3.zero, Quaternion.identity);
        }
        else if(this.delta > this.span)
        {
            this.delta = 0;
        }
    }
}
