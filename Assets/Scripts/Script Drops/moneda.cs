using UnityEngine;

public class Moneda : MonoBehaviour
{
    // TODO(UI): Valor que suma esta moneda y referencia opcional a MoneyUI para actualizar el HUD al recogerla.
    [SerializeField] private int valorMoneda = 1;
    [SerializeField] private MoneyUI moneyUI;

    // NOTE(UI): Acumulador estático provisional porque Moneda.cs aún no tenía contador de dinero en el back.
    private static int totalMonedas = 0;

    // FIX(UI): Evita que se sume doble si dos colliders del jugador disparan OnTriggerEnter2D en el mismo frame antes de destruirse.
    private bool _yaRecogida = false;

    private void Awake()
    {
        // NOTE(UI): Como las monedas pueden instanciarse desde CajaDestructible en runtime, busca MoneyUI si no se asignó en el prefab.
        if (moneyUI == null)
        {
            moneyUI = FindFirstObjectByType<MoneyUI>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_yaRecogida) return;

        if (collision.CompareTag("Player"))
        {
            // FIX(UI): Marca la moneda como recogida de inmediato para bloquear reentradas en el mismo frame.
            _yaRecogida = true;

            // FIX(UI): Suma el valor de la moneda al total y refresca MoneyUI antes de destruir el objeto.
            totalMonedas += valorMoneda;

            if (moneyUI == null)
            {
                moneyUI = FindFirstObjectByType<MoneyUI>();
            }

            if (moneyUI != null)
            {
                moneyUI.RefreshMoney(totalMonedas);
            }

            Destroy(gameObject); // Destruir la moneda al ser recogida
        }
    }
}