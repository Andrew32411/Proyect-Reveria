using UnityEngine;

public class CajaDestructible : MonoBehaviour
{
    public GameObject[] posiblesDrops; // Array de objetos que pueden ser droppeados
    public float dropChance = 0.5f; // Probabilidad de que se haga
    private bool isDestroyed = false; // Variable para controlar si la caja ya ha sido destruida   

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ataque") && !isDestroyed)
        {
            Destruir();
        }
    }

     void Destruir()
    {
        isDestroyed = true; // Marcar la caja como destruida
        if (Random.value < dropChance && posiblesDrops.Length > 0)
        {
            int Index = Random.Range(0, posiblesDrops.Length);
            Instantiate(posiblesDrops[Index], transform.position, Quaternion.identity);
        }
        Destroy(gameObject); // Destruir la caja
    }
}
   