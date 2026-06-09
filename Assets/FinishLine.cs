using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Call the win screen function inside the GameManager
            GameManager.instance.CompleteLevel(); 
        }
    }
}
