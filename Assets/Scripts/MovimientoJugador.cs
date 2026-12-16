using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{

    public float velocidad;
    public float fuerzaSalto;

    // Referencia al Rigidbody
    public Rigidbody2D rb;

    public bool grounded;

    public Animator animator;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Start Llamado");
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        Jump();
    }

    void Move() {
        bool isWalking = false;
        int direccion = +1; // +1, -1 segun donde mire

        // Moverse a la derecha
        if (Input.GetKey("d")) {
            isWalking = true;
            transform.position += new Vector3(velocidad * Time.deltaTime, 0, 0);
        }
        
        // Moverse a la izquierda cuando pulsas la a
        if (Input.GetKey("a")) {
            direccion = -1;
            isWalking = true;
            transform.position += new Vector3(-velocidad * Time.deltaTime, 0, 0);
        }


        transform.localScale = new Vector3(direccion, 1, 1);


        animator.SetBool("isWalking", isWalking);
    }

    void Jump() {
        // Salto usando las físicas del rigidbody
        if (Input.GetKeyDown(KeyCode.Space) && grounded) {
            rb.AddForce(transform.up * fuerzaSalto);
        }
    }
}


// Como deberia ser el final del juego:
// DataPersistente.haGanado = true;
// SceneManager.LoadScene("FinalScene");