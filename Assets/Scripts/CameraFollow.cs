using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset = new Vector3(0, 0, -3);

    void LateUpdate()
    {
        //Avoids error if no player reference
        if (player == null) return;
        
        //rotates the offset with the players rotation, without it the camera would spin on its yaw at the same rate as the player
        transform.position = player.transform.position + player.transform.rotation * offset;
        //Alings the camera's forward with the players, without it, the camera would rotate without looking at the player
        transform.rotation = player.transform.rotation;
    }
}
