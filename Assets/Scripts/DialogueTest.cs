using UnityEngine;

public class DialogueTest : MonoBehaviour
{
    void Start()
    {
        // Вызываем диалог через 1 секунду после запуска
        Invoke("RunTest", 1f);
    }

    void RunTest()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartCalmDialogue();
        }
    }
}