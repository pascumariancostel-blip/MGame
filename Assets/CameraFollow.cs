using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Drag your Player here in the inspector
    public float yOffset = 1f; // Keeps the camera slightly above the player

    void LateUpdate()
    {
        if (target != null)
        {
            // Match the player's X and Y positions, but keep the camera's original Z depth (-10)
            transform.position = new Vector3(target.position.x, target.position.y + yOffset, -10f);
        }
    }
}