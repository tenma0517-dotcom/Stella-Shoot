using UnityEngine;
using UnityEngine.SceneManagement;
public class RetryButtonManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Retry()
    {
        Time.timeScale = 1f;
        // 現在のシーンを最初から読み直す
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
    }
}
