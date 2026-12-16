using System.Collections;
using UnityEngine;
using TMPro;

public class Moneda : MonoBehaviour
{
    public ParticleSystem particles;
    public SpriteRenderer sprite;

    // Desactivar también las colisiones (public Collider2D collider)

    public TextMeshProUGUI texto;

    void Start() {
        particles.Stop();
    }

    void CogerMoneda() {
        particles.Play();
        sprite.enabled = false;
        
        // Ejecutar un metodo dentro de 1 segundo
        // Invoke("ActualizarTexto", 1);
        // También se puede hacer con una corutina. La sintaxis es larga y rara, pero tiene algunas ventajas.
        StartCoroutine("ActualizarTextoCoroutine");

        Destroy(gameObject, 4); // Dentro de 4 segundos destruimos el objeto
    }
    
    void OnTriggerEnter2D(Collider2D other) {

        // if (other.gameObject.tag == "Player") {
        if (other.CompareTag("Player")) {
            CogerMoneda();
        }
        else {
            Debug.Log("Moneda toca algo que no es player");
        }
    }

    void ActualizarTexto() {
        texto.text = "1";
    }

    // La coroutina. Necesita "using System.Collections"
    IEnumerator ActualizarTextoCoroutine() {
        // Esperar un segundo y medio:
        yield return new WaitForSeconds(1.5f);
        texto.text = "1";
    }


    void OnTriggerExit2D(Collider2D other) {
    }

    void OnTriggerStay2D(Collider2D other) {
    }
}
