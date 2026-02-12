using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject pancakePrefab;

    // スコアのUI
    public TextMeshProUGUI scoreText;

    // ゲームオーバーパネル
    public GameObject gameOverPanel;

    // リザルト用テキスト
    public TextMeshProUGUI resultText;

    // サウンド
    public AudioClip spawnSound;

    private AudioSource audioSource;

    public int pancakeScore = 0;

    bool isGameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pancakeScore = 0;

        audioSource = GetComponent<AudioSource>();

        gameOverPanel.SetActive(false);
        resultText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // ゲームオーバー時は操作を受け付けない
        if (isGameOver) return;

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
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // 出現位置を決定
        Vector2 spawnPos = new Vector2(mousePos.x, mousePos.y);

        Instantiate(pancakePrefab, spawnPos, Quaternion.identity);

        // サウンドを再生
        if (spawnSound != null && audioSource != null)
        {
            // 連続で生成されたとき音が途切れないようにするためにPlayOneShotを使う
            audioSource.PlayOneShot(spawnSound);
        }
    }

    // パンケーキスコアを増やす
    public void AddPancakeScore()
    {

        // こっちにも一応
        if (isGameOver) return;

        pancakeScore++;

        // ここでUIを更新
        scoreText.text = pancakeScore.ToString();

    }

    // ゲームオーバー処理
    public void GameOver()
    {
        if (isGameOver) return; 
        isGameOver = true;

        // リザルトテキストを更新
        scoreText.gameObject.SetActive(false);
        resultText.gameObject.SetActive(true);
        resultText.text = "積み上げた枚数 :  " + pancakeScore.ToString() + "枚";

        // パネルを表示
            gameOverPanel.SetActive(true);
    }

    // リトライ用ボタン
    public void OnRetryClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // タイトル遷移用ボタン
    public void OnTitleClicked()
    {
        SceneManager.LoadScene("TitleScene");
    }
}
