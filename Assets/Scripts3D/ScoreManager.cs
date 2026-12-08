
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("Puntaje")]
    public int puntaje = 0;
    public int combo = 0;
    public int comboMaximo = 0;

    public int notasCorrectas = 0;
    public int notasFalladas = 0;

    [Header("Energia Andina")]
    [Range(0f, 100f)]
    public float energiaAndina = 0f;

    public bool poderActivo = false;
    public float consumoPorSegundo = 10f;
    public float energiaMinima = 50f;

    [System.Serializable]
    public class DatosJugador
    {
        public int puntaje, combo, comboMaximo, notasCorrectas, notasFalladas;
        public float energiaAndina;
        public bool poderActivo;
    }
    public DatosJugador jugador2 = new DatosJugador();
    private SongSelect selector;

    [Header("Rendimiento / derrota estilo juego de ritmo")]
    [Range(0f, 100f)] public float rendimientoInicial = 72f;
    [Range(0f, 20f)] public float recompensaAcierto = 3.2f;
    [Range(0f, 30f)] public float penalizacionFallo = 9f;
    [Range(1f, 40f)] public float zonaRoja = 24f;
    [Range(1f, 20f)] public float segundosRojosParaPerder = 7f;

    [System.Serializable]
    public class MedidorRendimiento
    {
        public float nivel = 72f;
        public float tiempoEnRojo;
        public bool eliminado;
    }
    public MedidorRendimiento rendimiento1 = new MedidorRendimiento();
    public MedidorRendimiento rendimiento2 = new MedidorRendimiento();
    bool derrotaMostrada;

    public float NivelRendimiento(int jugador) => Medidor(jugador).nivel;
    public float TiempoEnRojo(int jugador) => Medidor(jugador).tiempoEnRojo;
    public bool EstaEliminado(int jugador) => Medidor(jugador).eliminado;
    MedidorRendimiento Medidor(int jugador) => jugador == 0 ? rendimiento1 : rendimiento2;

    void CambiarRendimiento(int jugador, float incremento)
    {
        MedidorRendimiento estado = Medidor(jugador);
        if (estado.eliminado) return;
        estado.nivel = Mathf.Clamp(estado.nivel + incremento, 0f, 100f);
        if (estado.nivel > zonaRoja) estado.tiempoEnRojo = 0f;
    }

    void ActualizarRendimiento()
    {
        int participantes = selector != null && selector.cantidadJugadores == 2 ? 2 : 1;
        int eliminados = 0;
        for (int i = 0; i < participantes; i++)
        {
            MedidorRendimiento estado = Medidor(i);
            if (!estado.eliminado)
            {
                if (estado.nivel <= zonaRoja)
                {
                    estado.tiempoEnRojo += Time.deltaTime;
                    if (estado.tiempoEnRojo >= segundosRojosParaPerder)
                    {
                        estado.eliminado = true;
                        Debug.Log("Charango Hero: jugador " + (i + 1) + " eliminado por rendimiento rojo.");
                    }
                }
                else estado.tiempoEnRojo = 0f;
            }
            if (estado.eliminado) eliminados++;
        }
        // En 2P el otro participante sigue jugando si solo uno queda eliminado.
        if (!derrotaMostrada && eliminados == participantes)
        {
            derrotaMostrada = true;
            PausaJuego pausa = FindFirstObjectByType<PausaJuego>();
            if (pausa != null) pausa.MostrarDerrota(participantes);
            else Debug.LogWarning("Charango Hero: no se encontro PausaJuego para mostrar derrota.");
        }
    }
    public void ReiniciarPartida()
    {
        puntaje = combo = comboMaximo = notasCorrectas = notasFalladas = 0;
        energiaAndina = 0; poderActivo = false;
        jugador2 = new DatosJugador();
        rendimiento1 = new MedidorRendimiento { nivel = rendimientoInicial };
        rendimiento2 = new MedidorRendimiento { nivel = rendimientoInicial };
        derrotaMostrada = false;
    }
    // Una fuente unica para los dos HUD: la energia tambien se usa en el
    // efecto visual de las notas y en el calculo del multiplicador.
    public bool PoderActivo(int jugador) { return jugador == 0 ? poderActivo : jugador2.poderActivo; }
    public float Energia(int jugador)
    {
        return jugador == 0 ? energiaAndina : jugador2.energiaAndina;
    }
    public bool PoderDisponible(int jugador)
    {
        return !PoderActivo(jugador) && Energia(jugador) >= energiaMinima;
    }
    public int Puntaje(int jugador) { return jugador == 0 ? puntaje : jugador2.puntaje; }
    public int Combo(int jugador) { return jugador == 0 ? combo : jugador2.combo; }
    public float Precision(int jugador)
    {
        int buenas = jugador == 0 ? notasCorrectas : jugador2.notasCorrectas;
        int malas = jugador == 0 ? notasFalladas : jugador2.notasFalladas;
        int total = buenas + malas;
        return total == 0 ? 100f : 100f * buenas / total;
    }
    public int Multiplicador(int jugador)
    {
        return jugador == 0 ? ObtenerMultiplicador() : MultiplicadorJugador2();
    }

    // Premio pequeño y continuo mientras se sostiene una nota larga.
    // No modifica los contadores de notas acertadas; funciona en ambos jugadores.
    public void SumarSostenido(int jugador, int puntosBase)
    {
        if (puntosBase <= 0 || EstaEliminado(jugador)) return;
        if (jugador == 0)
            puntaje += puntosBase * ObtenerMultiplicador();
        else
            jugador2.puntaje += puntosBase * MultiplicadorJugador2();
    }

    public void NotaPerfecta(int jugador)
    {
        if (EstaEliminado(jugador)) return;
        if (jugador == 0) { NotaPerfecta(); return; }
        CambiarRendimiento(1, recompensaAcierto);
        jugador2.combo++; jugador2.notasCorrectas++;
        jugador2.puntaje += 100 * MultiplicadorJugador2();
        jugador2.comboMaximo = Mathf.Max(jugador2.comboMaximo, jugador2.combo);
    }
    public void NotaFallada(int jugador)
    {
        if (EstaEliminado(jugador)) return;
        if (jugador == 0) { NotaFallada(); return; }
        CambiarRendimiento(1, -penalizacionFallo);
        jugador2.combo = 0; jugador2.notasFalladas++;
    }
    public void AgregarEnergia(float cantidad, int jugador)
    {
        if (jugador == 0) { AgregarEnergia(cantidad); return; }
        if (!jugador2.poderActivo) jugador2.energiaAndina = Mathf.Clamp(jugador2.energiaAndina + cantidad, 0f, 100f);
    }
    public int MultiplicadorJugador2()
    {
        int c = jugador2.combo;
        return (c >= 30 ? 4 : c >= 20 ? 3 : c >= 10 ? 2 : 1) * (jugador2.poderActivo ? 2 : 1);
    }
    void Awake()
    {
        Instance = this;
        selector = FindFirstObjectByType<SongSelect>();
    }

    // Se utiliza la misma energia que ya estaba en el proyecto.
    // ESPACIO: jugador 1; SHIFT DERECHO: jugador 2.
    // Enter y Esc quedan reservados para el menu de pausa.
    void Update()
    {
        if (Time.timeScale <= 0f) return;

        // Evitar activar energia mientras se navegan los menus.
        if (selector == null) selector = FindFirstObjectByType<SongSelect>();
        if (selector == null || selector.session == null || !selector.session.playing)
            return;

        if (Input.GetKeyDown(KeyCode.Space)) ActivarPoder(0);
        if (selector.cantidadJugadores == 2 && Input.GetKeyDown(KeyCode.RightShift))
            ActivarPoder(1);

        if (poderActivo)
        {
            energiaAndina = Mathf.Max(0f, energiaAndina - consumoPorSegundo * Time.deltaTime);
            if (energiaAndina <= 0f) poderActivo = false;
        }

        if (selector.cantidadJugadores == 2 && jugador2.poderActivo)
        {
            jugador2.energiaAndina = Mathf.Max(0f,
                jugador2.energiaAndina - consumoPorSegundo * Time.deltaTime);
            if (jugador2.energiaAndina <= 0f) jugador2.poderActivo = false;
        }
        ActualizarRendimiento();
    }

    public void ActivarPoder(int jugador)
    {
        if (EstaEliminado(jugador) || !PoderDisponible(jugador)) return;
        if (jugador == 0)
        {
            poderActivo = true;
            Debug.Log("ENERGIA ANDINA JUGADOR 1 ACTIVADA");
        }
        else if (jugador == 1)
        {
            jugador2.poderActivo = true;
            Debug.Log("ENERGIA ANDINA JUGADOR 2 ACTIVADA");
        }
    }

    public void NotaPerfecta()
    {
        if (EstaEliminado(0)) return;
        CambiarRendimiento(0, recompensaAcierto);
        combo++;
        notasCorrectas++;

        puntaje += 100 * ObtenerMultiplicador();

        if (combo > comboMaximo)
        {
            comboMaximo = combo;
        }
    }

    public void NotaBuena()
    {
        if (EstaEliminado(0)) return;
        CambiarRendimiento(0, recompensaAcierto * .65f);
        combo++;
        notasCorrectas++;

        puntaje += 50 * ObtenerMultiplicador();

        if (combo > comboMaximo)
        {
            comboMaximo = combo;
        }
    }

    public void NotaFallada()
    {
        if (EstaEliminado(0)) return;
        CambiarRendimiento(0, -penalizacionFallo);
        combo = 0;
        notasFalladas++;
    }

    
    public int ObtenerMultiplicador()
    {
        int multiplicador = 1;

        // Multiplicador normal por combo
        if (combo >= 30)
        {
            multiplicador = 4;
        }
        else if (combo >= 20)
        {
            multiplicador = 3;
        }
        else if (combo >= 10)
        {
            multiplicador = 2;
        }

        // Energia Andina: duplica los puntos
        if (poderActivo)
        {
            multiplicador *= 2;
        }

        return multiplicador;
    }


    public int MultiplicadorPoder()
    {
        return poderActivo ? 2 : 1;
    }

    public void AgregarEnergia(float cantidad)
    {
        if (poderActivo) return;

        energiaAndina = Mathf.Clamp(
            energiaAndina + cantidad, 0f, 100f
        );
    }

    public void ActivarPoder()
    {
        ActivarPoder(0);
    }

    public float ObtenerPrecision()
    {
        int totalNotas = notasCorrectas + notasFalladas;

        if (totalNotas == 0)
        {
            return 100f;
        }

        return (float)notasCorrectas / totalNotas * 100f;
    }
}
