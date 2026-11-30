using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{

    public void StartGame()
    {
        SceneManager.LoadScene("Level_1");
    }


    public void LoadLevel (string levelName)
    {
        SceneManager.LoadScene(levelName);
    }


    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; //stoppt den Play-Modus im Unity Editor
#endif
    }



}
