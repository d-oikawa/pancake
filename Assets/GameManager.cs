using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject pancakePrefab;
    public float spawnHeight = 8.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // マウス左クリックでパンケーキを出現させる
        if (Input.GetMouseButtonDown(0))
        {
            SpawnPancake();
        }
    }

    // パンケーキの出現処理
    void SpawnPancake()
    {
        // マウスの位置を取得
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // 出現位置を決定
        Vector3 spawnPos = new Vector3(mousePos.x, spawnHeight, 0);

        // 3. プレハブから実体を生成（Instantiate）
        Instantiate(pancakePrefab, spawnPos, Quaternion.identity);
    }
}
