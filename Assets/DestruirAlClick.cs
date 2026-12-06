using UnityEngine;

public class DestruirAlClick : MonoBehaviour
{
    private static int ultimoFrameRecompensado = -1;

    private void OnMouseDown()
    {
        // Varias escarchas pueden superponerse: un clic solo recompensa una vez.
        if (ultimoFrameRecompensado != Time.frameCount)
        {
            ultimoFrameRecompensado = Time.frameCount;
            IgnisController ignis = FindFirstObjectByType<IgnisController>();
            if (ignis != null) ignis.Limpiar();
        }
        Destroy(gameObject);
    }
}
