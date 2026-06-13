using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    private bool isPlayerInRange = false;

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
            SceneManager.LoadScene("MyRoom");
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player")) isPlayerInRange = true;
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player")) isPlayerInRange = false;
    }
}