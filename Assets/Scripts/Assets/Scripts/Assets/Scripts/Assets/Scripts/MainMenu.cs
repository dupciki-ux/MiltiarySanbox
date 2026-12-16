
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string firstMap = "Field";

    public void StartGame()
    {
        SceneManager.LoadScene(firstMap);
    }

    public void OpenField()
    {
        SceneManager.LoadScene("Field");
    }

    public void OpenEnemyBase()
    {
        SceneManager.LoadScene("EnemyBase");
    }

    public void OpenFriendlyBase()
    {
        SceneManager.LoadScene("FriendlyBase");
    }

    public void OpenWinterForest()
    {
        SceneManager.LoadScene("WinterForest");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
