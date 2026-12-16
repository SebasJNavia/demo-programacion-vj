using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform target;                 // El Player
    
    [Header("Posición relativa al Player")]
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 2f, -4f);
    [SerializeField] private float followSpeed = 10f;          // 0 = sigue instantáneo
    
    [Header("Mirada")]
    [SerializeField] private bool lookAtTarget = true;
    [SerializeField] private float lookHeight = 0.5f;          // altura del punto al que mira
    
    private void LateUpdate()
    {
        if (target == null) return;
    
        // Posición local respecto al Player (padre). Hereda su rotación en Y solo.
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            localOffset,
            followSpeed * Time.deltaTime
        );
    
        if (lookAtTarget)
        {
            // Mira un poco más arriba del centro del Player
            Vector3 puntoMirada = target.position + Vector3.up * lookHeight;
            transform.LookAt(puntoMirada, Vector3.up);
        }
        else
        {
            // Sin LookAt: mira hacia donde mira el Player
            transform.localRotation = Quaternion.identity;
        }
    }
}