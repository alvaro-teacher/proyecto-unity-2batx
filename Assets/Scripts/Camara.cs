using UnityEngine;

public class Camara : MonoBehaviour
{
    public MovimientoJugador jugador;

    public float zCamara = -10;

    // Unity recomienda que si mueves la cámara no uses Update si no LateUpdate
    void LateUpdate()
    {
        // Cambiar x, y, z
        // transform.position = jugador.transform.position;

        // Cambiar x, y pero z no. La de z debería ser siempre el valor original (-10)

        Vector3 destino = new Vector3(jugador.transform.position.x, jugador.transform.position.y, zCamara);
        Vector3 origen = transform.position;

        // Recorrer solo un 10% de la distancia entre la posicion original y el destino
        transform.position = Vector3.Lerp(origen, destino, 0.1f);
    }
}
