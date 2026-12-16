
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapSelector : MonoBehaviour
{
    public string enemyBaseScene = "EnemyBase";
    public string friendlyBaseScene = "FriendlyBase";
    public string winterForestScene = "WinterForest";
    public string fieldScene = "Field";

    public void LoadEnemyBase()
    {
        LoadMap(enemyBaseScene);
    }

    public void LoadFriendlyBase()
    {
        LoadMap(friendlyBaseScene);
    }

    public void LoadWinterForest()
    {
        LoadMap(winterForestScene);
    }

    public void LoadField()
    {
        LoadMap(fieldScene);
    }

    private void LoadMap(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
