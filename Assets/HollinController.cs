using UnityEngine;

public class HollinController : MonoBehaviour
{
    public static HollinController Instancia;

    private SpriteRenderer sr;
    [Range(0f, 1f)]
    public float nivelSuciedad = 0.3f; // Nivel inicial
    public float velocidadEnsuciado = 0.03f; // Qué tan rápido se ensucia por segundo

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        ActualizarOpacidad();
    }

    void Update()
    {
        // El farol se va ensuciando con el tiempo
        if (nivelSuciedad < 1f)
        {
            nivelSuciedad += velocidadEnsuciado * Time.deltaTime;
            ActualizarOpacidad();
        }
    }

    public void LimpiarFarol(float cantidad)
    {
        // Se reduce el hollín
        nivelSuciedad = Mathf.Clamp01(nivelSuciedad - cantidad);
        ActualizarOpacidad();
    }

    void ActualizarOpacidad()
    {
        if (sr != null)
        {
            Color c = sr.color;
            // El alpha máximo de oscuridad será 0.75 para no tapar el juego al 100%
            c.a = Mathf.Lerp(0f, 0.75f, nivelSuciedad);
            sr.color = c;
        }
    }
}