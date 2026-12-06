using UnityEngine;
using UnityEngine.SceneManagement;

// Se instala automaticamente y carga los WAV de Assets/Resources/IgnisAudio.
public class IgnisAudioController : MonoBehaviour
{
    private AudioSource musica;
    private AudioSource fuego;
    private AudioSource pano;
    private AudioSource efectos;

    private AudioClip alimentar, acariciar, escarcha, transformacion, derrota, reintentar;
    private IgnisController ignis;
    private DraggableItem limpiador;
    private Vector3 posicionPano;
    private float energiaAnterior, animoAnterior, limpiezaAnterior;
    private bool primeraEscena = true;
    private bool partidaTerminada;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CrearAlIniciar()
    {
        if (FindFirstObjectByType<IgnisAudioController>() != null) return;
        GameObject objeto = new GameObject("Ignis Audio");
        DontDestroyOnLoad(objeto);
        objeto.AddComponent<IgnisAudioController>();
    }

    private AudioClip Cargar(string nombre)
    {
        AudioClip clip = Resources.Load<AudioClip>("IgnisAudio/" + nombre);
        if (clip == null) Debug.LogWarning("Falta audio: " + nombre);
        return clip;
    }

    private AudioSource Fuente(float volumen, bool repetir)
    {
        AudioSource fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = repetir;
        fuente.volume = volumen;
        fuente.spatialBlend = 0f;
        return fuente;
    }

    private void Awake()
    {
        musica = Fuente(0.16f, true);
        fuego = Fuente(0.10f, true);
        pano = Fuente(0.20f, true);
        efectos = Fuente(0.48f, false);

        musica.clip = Cargar("09_melodia_taller_loop");
        fuego.clip = Cargar("01_fuego_ambiente_loop");
        pano.clip = Cargar("05_pano_frotar_loop");
        alimentar = Cargar("02_alimentar_carbon");
        acariciar = Cargar("03_acariciar_animo");
        escarcha = Cargar("04_romper_escarcha");
        transformacion = Cargar("06_transformacion_magica");
        derrota = Cargar("07_game_over_llama");
        reintentar = Cargar("08_reintentar");

        if (musica.clip != null) musica.Play();
        if (fuego.clip != null) fuego.Play();
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    private void Sonar(AudioClip clip)
    {
        if (clip != null) efectos.PlayOneShot(clip);
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        ignis = FindFirstObjectByType<IgnisController>();
        limpiador = null;
        foreach (DraggableItem item in FindObjectsByType<DraggableItem>(FindObjectsSortMode.None))
        {
            if (item.tipo == DraggableItem.TipoItem.Limpiador)
            {
                limpiador = item;
                posicionPano = item.transform.position;
                break;
            }
        }
        if (ignis != null)
        {
            energiaAnterior = ignis.energia;
            animoAnterior = ignis.animo;
            limpiezaAnterior = ignis.limpieza;
        }
        partidaTerminada = false;
        pano.Stop();
        musica.volume = 0.16f;
        if (fuego.clip != null && !fuego.isPlaying) fuego.Play();
        if (!primeraEscena) Sonar(reintentar);
        primeraEscena = false;
    }

    private void Update()
    {
        if (ignis == null) return;

        if (!partidaTerminada && ignis.energia <= 0f)
        {
            partidaTerminada = true;
            pano.Stop();
            fuego.Stop();
            musica.volume = 0.07f;
            Sonar(derrota);
        }
        else if (!partidaTerminada)
        {
            // Los aumentos vienen de las interacciones existentes del juego.
            if (ignis.energia > energiaAnterior + 2f) Sonar(alimentar);
            if (ignis.animo > animoAnterior + 2f) Sonar(acariciar);
            if (ignis.limpieza > limpiezaAnterior + 2f) Sonar(escarcha);
            if (energiaAnterior < ignis.umbralMagico && ignis.energia >= ignis.umbralMagico)
                Sonar(transformacion);

            bool frotando = limpiador != null && Input.GetMouseButton(0) &&
                Vector3.Distance(limpiador.transform.position, posicionPano) > 0.25f &&
                Mathf.Abs(limpiador.transform.position.x) < 1.8f &&
                Mathf.Abs(limpiador.transform.position.y) < 2.5f;
            if (frotando && !pano.isPlaying && pano.clip != null) pano.Play();
            if (!frotando && pano.isPlaying) pano.Stop();
        }

        energiaAnterior = ignis.energia;
        animoAnterior = ignis.animo;
        limpiezaAnterior = ignis.limpieza;
    }
}
