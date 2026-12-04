using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneMove : MonoBehaviour
{
    public string sceneName;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) { Go(); }
    }
    public bool resetData;
    public void Go()
    {
        if (resetData) { GameData.Reset(); }
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
