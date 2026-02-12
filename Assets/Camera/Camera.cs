using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameManager gameManager;

    // 3枚ごとに、どれだけ変化させるか
    public float stepY = 4.0f;    // 高さ
    public float stepSize = 1.5f; // ズーム（引き）

    private Camera cam;
    private float startY;
    private float startSize;

    void Start()
    {
        cam = GetComponent<Camera>();
        startY = transform.position.y;
        startSize = cam.orthographicSize;
    }

    void Update()
    {
        // NULLチェック
        if (gameManager == null) return;

        //3枚ごとにカメラの距離を遠くする
        int Cameralevel = gameManager.pancakeScore / 3;

        //　段階的にカメラのズーム値を大きくする
        float zoomLevel = 1.0f + 0.4f * Cameralevel;

        // 計算した位置を変更
        float targetY = startY + (Cameralevel * stepY) * zoomLevel;
        float targetSize = startSize + (Cameralevel * stepSize) * zoomLevel;

        // カメラの位置とズームを更新
        transform.position = new Vector3(transform.position.x, targetY, -10);
        cam.orthographicSize = targetSize;
    }
}