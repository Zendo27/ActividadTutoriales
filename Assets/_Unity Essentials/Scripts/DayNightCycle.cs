using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Duración en segundos de un día completo (360°) en el juego.")]
    [SerializeField] private float dayDurationInSeconds = 120f;

    private void Update()
    {
        // Calculamos los grados por segundo según la duración del día
        float degreesPerSecond = 360f / dayDurationInSeconds;

        // Rotamos la luz alrededor del eje X
        transform.Rotate(Vector3.right * degreesPerSecond * Time.deltaTime);
    }
}
