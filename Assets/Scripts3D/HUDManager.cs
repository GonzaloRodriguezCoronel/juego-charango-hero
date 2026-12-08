using UnityEngine;
using TMPro;

// El HUD original tenia textos anclados fuera de la vista, y duplicaba
// los marcadores nuevos. El marcador responsivo de FestivalMultijugadorUI
// se usa en 1P (solo jugador 1) y en 2P (ambos jugadores).
public class HUDManager : MonoBehaviour
{
    public TMP_Text puntajeTexto;
    public TMP_Text comboTexto;
    public TMP_Text multiplicadorTexto;
    public TMP_Text precisionTexto;

    Canvas canvasAnterior;

    void Awake()
    {
        canvasAnterior = GetComponent<Canvas>();
        OcultarHudAnterior();
    }

    void OcultarHudAnterior()
    {
        if (canvasAnterior != null) canvasAnterior.enabled = false;
        if (puntajeTexto != null) puntajeTexto.enabled = false;
        if (comboTexto != null) comboTexto.enabled = false;
        if (multiplicadorTexto != null) multiplicadorTexto.enabled = false;
        if (precisionTexto != null) precisionTexto.enabled = false;
    }

    void LateUpdate()
    {
        // No reactivar el viejo Canvas cuando cambia el numero de jugadores.
        OcultarHudAnterior();
    }
}
