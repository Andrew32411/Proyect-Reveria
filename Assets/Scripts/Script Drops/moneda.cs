using UnityEngine;

public class Moneda : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Aquí puedes agregar la lógica para aumentar el puntaje del jugador o cualquier otra acción que desees realizar al recoger la moneda.
            Destroy(gameObject); // Destruir la moneda al ser recogida
        }
    }
}
