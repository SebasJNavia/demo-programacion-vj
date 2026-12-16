using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset = new Vector3(0, 0, -3);

    void LateUpdate()
    {
        //Avoids error if no player reference
        if (player == null) return;
        
        
        transform.position = player.transform.position + player.transform.rotation * offset;
        transform.rotation = player.transform.rotation;
    }
}
