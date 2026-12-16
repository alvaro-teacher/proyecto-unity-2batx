using UnityEngine;

public class DataPersistente : MonoBehaviour
{
    // La palabra static significa que un atributo
    // es igual para todas las copias de esta clase
    // Si lo modificamos desde un script cualquiera,
    // se modifica para todos los scripts

    public static int numMonedas;
    public static bool haGanado;
}
