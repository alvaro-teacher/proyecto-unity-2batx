using UnityEngine;

public class DetectorSuelos : MonoBehaviour
{
    public MovimientoJugador jugador;

    void OnTriggerEnter2D(Collider2D other) {
        // La variable "grounded" de MovimientoJugador sea true
        jugador.grounded = true;
    }

    void OnTriggerExit2D(Collider2D other) {
        // La variable "grounded" de MovimientoJugador sea false
        jugador.grounded = false;
    }
}
