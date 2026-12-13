using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2f, -5f);

    void LateUpdate()
    {
        if (target == null) return;

        // Mantiene la distancia rotando junto con el jugador
        transform.position = target.position + target.rotation * offset;

        // Alinea el forward de la camara con el forward del jugador
        transform.rotation = target.rotation;
    }
}