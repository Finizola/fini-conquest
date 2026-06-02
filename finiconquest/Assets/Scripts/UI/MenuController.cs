using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    void Start()
    {
        var btnJogar = transform.Find("ButtonPanel/BtnJogar")?.GetComponent<Button>();
        if (btnJogar) btnJogar.onClick.AddListener(LoadRandomBattle);

        var btnSair = transform.Find("ButtonPanel/BtnSair")?.GetComponent<Button>();
        if (btnSair) btnSair.onClick.AddListener(QuitGame);
    }

    void LoadRandomBattle()
    {
        int total = SceneManager.sceneCountInBuildSettings;
        if (total > 1)
            SceneManager.LoadScene(Random.Range(1, total));
    }

    void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
