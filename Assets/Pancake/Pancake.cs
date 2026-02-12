using UnityEngine;

public class Pancake : MonoBehaviour
{
    // 着地済みかどうかのフラグ
    private bool hasLanded = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // すでに着地済みなら何もしない
        if (hasLanded) return;

        // ぶつかった相手のタグを確認
        if (collision.gameObject.CompareTag("Plate") || collision.gameObject.CompareTag("Pancake"))
        {
            // 着地したらフラグを立てる
            hasLanded = true;

            // GameManagerを探して、スコア追加を依頼する
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.AddPancakeScore();
            }
        }
    }
}
