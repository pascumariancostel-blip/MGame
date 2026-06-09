using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    public TextMeshProUGUI scoreText;
    public GameObject winPanel; // This will hold our pop-up screen
    
    private int score = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // Make sure the win panel is hidden when the game starts
        if(winPanel != null) winPanel.SetActive(false); 
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Coins: " + score;
    }

    public void CompleteLevel()
    {
        if(winPanel != null)
        {
            winPanel.SetActive(true); // Show the win screen!
            Time.timeScale = 0f;      // Freeze the game movement completely
        }
    }
}