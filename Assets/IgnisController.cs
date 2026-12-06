using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Necesario si quieres recargar la escena con un botón

public class IgnisController : MonoBehaviour
{
    [Header("Variables de Estado (0 a 100)")]
    [Range(0, 100)] public float energia = 70f;
    [Range(0, 100)] public float animo = 60f;
    [Range(0, 100)] public float limpieza = 80f;
    [Range(0, 35)] public float limpiezaPorEscarcha = 8f;

    [Header("Referencias UI")]
    public Slider sliderEnergia;
    public Slider sliderAnimo;
    public Slider sliderLimpieza;
    public GameObject panelGameOver; // Arrastra aquí tu panel de Game Over en el Inspector

    [Header("Decaimiento por segundo")]
    public float tasaDecaimiento = 2.0f;

    [Header("Movimiento Fluido (Flotación)")]
    public float velocidadFlotacion = 2.5f;
    public float amplitudFlotacion = 0.25f;

    [Header("Sprites y Transformación")]
    public Sprite spriteNormal;
    public Sprite spriteMagico;
    public Sprite spriteMuerto; // Asigna aquí el dibujo de Ignis apagado / muerto
    [Range(0, 100)] public float umbralMagico = 75f;

    private Vector3 posicionBase;
    private Vector3 escalaInicial;
    private SpriteRenderer spriteRenderer;
    private float multiplicadorClic = 1.0f;
    private bool estaMuerto = false;

void Start()
{
    Time.timeScale = 1f; // Reanuda el tiempo del motor al cargar o reiniciar

    posicionBase = transform.position;
    escalaInicial = transform.localScale;
    spriteRenderer = GetComponent<SpriteRenderer>();

    if (spriteRenderer != null && spriteNormal != null)
    {
        spriteRenderer.sprite = spriteNormal;
        spriteRenderer.color = Color.white;
    }

    if (panelGameOver != null)
    {
        panelGameOver.SetActive(false);
    }
}

    void Update()
    {
        // Si ya murió, detenemos todo el bucle de actualización
        if (estaMuerto) return;

        // 1. Timers: Decaimiento natural continuo
        energia = Mathf.Max(0, energia - (tasaDecaimiento * Time.deltaTime));
        animo = Mathf.Max(0, animo - (tasaDecaimiento * Time.deltaTime));
        limpieza = Mathf.Max(0, limpieza - (tasaDecaimiento * 0.8f * Time.deltaTime));

        // 2. Actualizar las barras en pantalla
        if (sliderEnergia != null) sliderEnergia.value = energia;
        if (sliderAnimo != null) sliderAnimo.value = animo;
        if (sliderLimpieza != null) sliderLimpieza.value = limpieza;

        // 3. Condición de Derrota / Game Over
        if (energia <= 0)
        {
            EjecutarGameOver();
            return;
        }

        // 4. Juice: Escala física reacciona a la energía y al clic
        multiplicadorClic = Mathf.Lerp(multiplicadorClic, 1.0f, Time.deltaTime * 8f);
        float factorEscala = Mathf.Lerp(0.5f, 1.2f, energia / 100f) * multiplicadorClic;
        transform.localScale = escalaInicial * factorEscala;

        // 5. Movimiento vertical fluido continuo
        float nuevaY = posicionBase.y + Mathf.Sin(Time.time * velocidadFlotacion) * amplitudFlotacion;
        transform.position = new Vector3(posicionBase.x, nuevaY, transform.position.z);

        // 6. Feedback visual: Cambio de sprite condicionado al umbral
        if (spriteRenderer != null && spriteNormal != null && spriteMagico != null)
        {
            spriteRenderer.sprite = (energia >= umbralMagico) ? spriteMagico : spriteNormal;
            spriteRenderer.color = Color.white;
        }
    }

    private void EjecutarGameOver()
{
    estaMuerto = true;
    energia = 0;

    // 1. Cambiar sprite al dibujo de Ignis muerto
    if (spriteRenderer != null && spriteMuerto != null)
    {
        spriteRenderer.sprite = spriteMuerto;
        spriteRenderer.color = Color.white;
    }

    // 2. Apagar la luz de Ignis
    var luz = GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>();
    if (luz != null)
    {
        luz.enabled = false;
    }

    // 3. Apagar el generador de escarcha automáticamente
    GameObject spawner = GameObject.Find("GestorSpawn");
    if (spawner != null)
    {
        spawner.SetActive(false);
    }

    // 4. Destruir todos los clones de escarcha que ya están en pantalla
    GameObject[] todosLosObjetos = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
    foreach (GameObject obj in todosLosObjetos)
    {
        if (obj != null && obj.name.Contains("ObstaculoEscarcha"))
        {
            Destroy(obj);
        }
    }

    // 5. Mostrar el texto de Game Over
    if (panelGameOver != null)
    {
        panelGameOver.SetActive(true);
    }

    // 6. Detener el juego
    Time.timeScale = 0f;
}

    private void OnMouseDown()
    {
        if (estaMuerto) return;

        animo = Mathf.Min(100, animo + 15f);
        multiplicadorClic = 1.35f;
    }

    public void Alimentar(Color nuevoColor)
    {
        if (estaMuerto) return;

        energia = Mathf.Min(100, energia + 30f);
    }

    public void Limpiar()
    {
        if (estaMuerto) return;

        limpieza = Mathf.Min(100, limpieza + limpiezaPorEscarcha);
    }

    // Función lista para enlazar a un botón de "Reiniciar" en la UI
public void ReiniciarPartida()
{
    Time.timeScale = 1f; // Descongela antes de recargar
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
}
