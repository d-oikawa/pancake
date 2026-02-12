using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;


    // BGMを管理する
    void Awake()
    {
        if (instance == null)
        {
            instance = this;

            // シーン移動しても破壊されないようにする
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // サウンドが重複しないようにする
            Destroy(gameObject);
        }
    }
}