using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Tell the GameManager to increase the score by 1
            GameManager.instance.AddScore(1);
            Destroy(gameObject); 
        }
    }
}