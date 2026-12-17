using UnityEngine;

public class FallTrigger2D : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Controleer of het object dat valt de speler is
        if (other.CompareTag("Player"))
        {
            gameManager.TriggerGameOverScreen();
        }
    }
}
