using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    // Start‚ğ‰Ÿ‚·‚ÆƒƒCƒ“ƒV[ƒ“‚É‘JˆÚ
    public void OnStartButtonClicked()
    {
       
        SceneManager.LoadScene("main Scene");
    }
    public void OnExitButtonClicked()
        {
        Application.Quit();
    }
}