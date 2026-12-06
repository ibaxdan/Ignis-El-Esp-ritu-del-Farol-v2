using UnityEngine;
using System.Collections;

public class DraggableItem : MonoBehaviour
{
    public enum TipoItem { Combustible, Limpiador }
    public TipoItem tipo;
    public Color colorLlamaAlAlimentar = new Color(1f, 0.4f, 0f); // Naranja por defecto

    private Vector3 posicionInicial;
    private Camera camaraPrincipal;
    private bool arrastrando = false;
    private bool estaListo = true;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private Vector3 escalaOriginal;

    void Start()
    {
        posicionInicial = transform.position;
        camaraPrincipal = Camera.main;
        escalaOriginal = transform.localScale;
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void OnMouseDown()
    {
        // Solo permite arrastrar si no está recargando
        if (estaListo)
        {
            arrastrando = true;
        }
    }

    private void OnMouseDrag()
    {
        if (arrastrando)
        {
            Vector3 posicionMouse = camaraPrincipal.ScreenToWorldPoint(Input.mousePosition);
            posicionMouse.z = 0;
            transform.position = posicionMouse;

            // Si es el cepillo y está en la zona del farol (cerca del centro)
            if (tipo == TipoItem.Limpiador)
            {
                // Revisa si está dentro del área del vidrio (ajusta 1.8f según el ancho del farol)
                if (Mathf.Abs(transform.position.x) < 1.8f && Mathf.Abs(transform.position.y) < 2.5f)
                {
                    // Limpia solo el hollín visual continuamente mientras frotas
                    if (HollinController.Instancia != null)
                    {
                        HollinController.Instancia.LimpiarFarol(0.4f * Time.deltaTime);
                    }
                }
            }
        }
    }

    private void OnMouseUp()
    {
        if (!arrastrando) return;
        arrastrando = false;

        // Comprobar si soltamos el objeto sobre el collider de Ignis
        // OverlapPoint puede devolver primero el collider del propio carbón.
        Collider2D[] contactos = Physics2D.OverlapPointAll(transform.position);
        foreach (Collider2D hit in contactos)
        {
            if (hit == col || !hit.CompareTag("Player")) continue;
            IgnisController ignis = hit.GetComponent<IgnisController>();
            if (ignis != null)
            {
                if (tipo == TipoItem.Combustible)
                {
                    ignis.Alimentar(colorLlamaAlAlimentar);
                    // Iniciar la recarga visual del carbón en la mesa
                    StartCoroutine(RutinaRecargaCarbon(2.5f));
                    return; // No ejecutamos el regreso instantáneo de abajo
                }
                else if (tipo == TipoItem.Limpiador)
                {
                    // Solo limpia la mancha visible de hollín si se suelta sobre el personaje
                    if (HollinController.Instancia != null)
                    {
                        HollinController.Instancia.LimpiarFarol(0.35f);
                    }
                }
            }
        }

        // Si no tocó a Ignis o si es el limpiador, regresa normal a la mesa
        transform.position = posicionInicial;
    }

    private IEnumerator RutinaRecargaCarbon(float duracion)
    {
        estaListo = false;
        if (col != null) col.enabled = false;

        // Regresar a la mesa como silueta tenue y más pequeña
        transform.position = posicionInicial;
        Color colorVacio = new Color(0.2f, 0.2f, 0.2f, 0.35f);
        Color colorNormal = Color.white;
        transform.localScale = escalaOriginal * 0.7f;

        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracion;

            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(colorVacio, colorNormal, t);
            }
            transform.localScale = Vector3.Lerp(escalaOriginal * 0.7f, escalaOriginal, t);

            yield return null;
        }

        // Efecto visual: Pequeño salto elástico al terminar de recargar
        if (spriteRenderer != null) spriteRenderer.color = colorNormal;
        transform.localScale = escalaOriginal * 1.25f;
        yield return new WaitForSeconds(0.08f);
        transform.localScale = escalaOriginal;

        if (col != null) col.enabled = true;
        estaListo = true;
    }
}
