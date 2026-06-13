using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitScene : MonoBehaviour
{
    public string sceneName = "MyRoom"; // Название твоей комнаты (где зеркало, кровать и т.д.)

    void Start()
    {
        // Назначаем действие при клике
        GetComponent<UnityEngine.UI.Button>().onClick.AddListener(Exit);
    }

    void Exit()
    {
        SceneManager.LoadScene(sceneName);
    }
}