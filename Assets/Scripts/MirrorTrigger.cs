using UnityEngine;

public class MirrorTrigger : MonoBehaviour
{
    public BathroomScenario scenario; // Перетащи сюда BathroomScenario из иерархии

        public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Триггер сработал, вошел объект: " + collision.name);
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Игрок опознан, вызываю TriggerInteraction");
            scenario.TriggerInteraction();
        }
    }
}

