using UnityEngine;
using UnityEngine.UI;

public class FnafCameraSystem : MonoBehaviour
{
    // Clase simple para organizar las fotos de cada habitación
    [System.Serializable]
    public class SalaDeCamara
    {
        public string nombreSala;       // Ej: "Comedor"
        public Sprite salaVacia;        // Foto de la sala sola
        public Sprite salaConEnemigo;   // Foto de la sala con el animatrónico
    }

    [Header("Referencias UI")]
    public Image monitorDisplay; // La imagen grande en el Canvas que muestra la cámara

    [Header("Conexión con la IA")]
    public AnimatronicAI referenciaEnemigo; // Arrastra aquí a tu objeto "Enemigo_Bonnie"

    [Header("Configuración de Salas")]
    // Aquí pondremos las fotos en el orden de la ruta del enemigo
    public SalaDeCamara[] baseDeDatosSalas;

    private int indiceCamaraActual = 0; // Qué cámara estamos mirando ahora mismo

    void Update()
    {
        // Actualizamos la imagen constantemente (o podrías hacerlo solo al cambiar cámara)
        ActualizarImagenMonitor();
    }

    // Llama a esta función desde los botones del mapa (CAM 1A, CAM 1B...)
    public void CambiarCamara(int nuevoIndice)
    {
        indiceCamaraActual = nuevoIndice;
        ActualizarImagenMonitor();
    }

    void ActualizarImagenMonitor()
    {
        // 1. Obtenemos la sala que estamos mirando
        SalaDeCamara salaActual = baseDeDatosSalas[indiceCamaraActual];

        // 2. Preguntamos a la IA: "¿Estás en esta sala?"
        // Comparamos el nombre de la sala actual con el nombre de donde está el enemigo
        if (salaActual.nombreSala == referenciaEnemigo.habitacionActual)
        {
            // SI ESTÁ: Mostramos la foto con el monstruo
            monitorDisplay.sprite = salaActual.salaConEnemigo;
        }
        else
        {
            // NO ESTÁ: Mostramos la sala vacía
            monitorDisplay.sprite = salaActual.salaVacia;
        }
    }
}
