using UnityEngine;
using System.Collections;

public class AnimatronicAI : MonoBehaviour
{
    [Header("Configuración de Dificultad")]
    [Range(0, 20)]
    public int aiLevel = 2; // Nivel de IA (0 a 20, estilo Custom Night)
    public float segundosParaMoverse = 5f; // Cada cuánto intenta moverse

    [Header("Ruta del Animatrónico")]
    // Lista de nombres de habitaciones para saber dónde está (Ej: "Escenario", "Comedor")
    public string[] rutaDeHabitaciones;

    [Header("Estado Actual")]
    public int indiceHabitacionActual = 0; // 0 es el inicio
    public string habitacionActual; // Solo para ver en el inspector

    [Header("Nombre del Enemigo")]
    public string nombreDelEnemigo;

    private void Start()
    {
        // Iniciamos el ciclo de movimiento
        habitacionActual = rutaDeHabitaciones[0];
        StartCoroutine(CicloDeMovimiento());
    }

    // Una Corrutina es perfecta para cosas que ocurren cada X segundos
    IEnumerator CicloDeMovimiento()
    {
        while (true) // Bucle infinito mientras el objeto exista
        {
            yield return new WaitForSeconds(segundosParaMoverse);
            IntentarMoverse();
        }
    }

    void IntentarMoverse()
    {
        // 1. La "Tirada de Dados"
        // Generamos un número entre 1 y 20
        int oportunidad = Random.Range(1, 21);

        // Si el número aleatorio es MENOR o IGUAL a tu nivel, te mueves.
        // Mientras más alto el aiLevel, más probable es que se mueva.
        if (oportunidad <= aiLevel)
        {
            AvanzarPosicion();
        }
        else
        {
            Debug.Log(nombreDelEnemigo + " intentó moverse pero falló la tirada.");
        }
    }

    void AvanzarPosicion()
    {
        // Verificamos si ya está en la puerta (penúltima posición)
        if (indiceHabitacionActual < rutaDeHabitaciones.Length - 1)
        {
            indiceHabitacionActual++;
            habitacionActual = rutaDeHabitaciones[indiceHabitacionActual];
            Debug.Log(nombreDelEnemigo + " se movió a: " + habitacionActual);

            // AQUÍ: Llamaríamos al sistema de cámaras para actualizar la imagen
            // CameraManager.instance.ActualizarPosicionEnemigo(...);
        }
        else
        {
            // Si intenta moverse y ya está al final de la ruta... ¡ATACA!
            IntentarEntrarOficina();
        }
    }

    void IntentarEntrarOficina()
    {
        // AQUÍ conectarás con tu script de la Puerta
        // bool puertaCerrada = GameManager.instance.puertaIzquierdaCerrada;

        // Simulación:
        bool puertaCerrada = false; // Cambia esto para probar

        if (puertaCerrada)
        {
            Debug.Log("¡Bloqueado! El animatrónico vuelve al inicio.");
            indiceHabitacionActual = Random.Range(0,2); // Resetear al escenario (o a una sala cercana)
            habitacionActual = rutaDeHabitaciones[0];
        }
        else
        {
            Debug.LogError("¡JUMPSCARE! Has perdido.");
            // SceneManager.LoadScene("GameOver");
        }
    }
}