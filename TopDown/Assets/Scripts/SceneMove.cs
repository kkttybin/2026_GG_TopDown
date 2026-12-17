
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMove : MonoBehaviour
{
    public string sceneName;

    [Header("데이터 초기화 여부")]
    public bool resetData;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Go();
        }
    }

    public void Go()
    {
        InventoryManager inventory =
            FindObjectOfType<InventoryManager>();

        if (resetData)
        {
            // 새 게임 등 데이터 초기화
            GameData.Reset();

            if (inventory != null)
            {
                inventory.ClearInventoryData();
            }
        }
        else
        {
            // 일반 씬 이동: 인벤토리 보존
            if (inventory != null)
            {
                inventory.SaveInventoryForSceneChange();
            }
        }

        Time.timeScale = 1f;
        InventoryManager.IsPaused = false;

        SceneManager.LoadScene(sceneName);
    }
}
