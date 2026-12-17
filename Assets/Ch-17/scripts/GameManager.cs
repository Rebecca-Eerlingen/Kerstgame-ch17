using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] 
    private GameObject GameOverPanel;

    void Start()
    {
        GameOverPanel.SetActive(false);
    }

    // Void gebruik je wanneer je een functie wilt maken die geen waarde teruggeeft.
    // In dit geval gebruiken we deze functie om het Game Over scherm te activeren wanneer de speler sterft.
    public void TriggerGameOverScreen ()
    {
        GameOverPanel.SetActive(true);

        Time.timeScale = 0f; // Pauzeert het spel door de tijdschaal op 0 te zetten, waardoor je niet verder kunt
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Zet de tijdschaal terug, zodat je weer verder kunt gaan
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Laad de huidige scene opnieuw, waardoor het spel opnieuw start
        // Laad de huidige scene opnieuw, waardoor het spel opnieuw start
    }
}
