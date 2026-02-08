using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverZone : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // 何かがぶつかったら呼ばれる関数
    void OnTriggerEnter2D(Collider2D other)
    {
        // パンケーキならゲームオーバー処理
        // 今回はシーンを初期化する
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
