using UnityEngine;

// Cuerda pulsada suave al tocar las teclas. Complementa la pista de audio
// sin alterar la puntuación, el tempo, las notas largas ni la canción.
public class TeclasCharangoAudio : MonoBehaviour
{
    private AudioSource fuente;
    private AudioClip[] sonidos = new AudioClip[5];
    void Awake()
    {
        fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f;
        fuente.loop = false;
        fuente.volume = 0.58f;
        fuente.priority = 90;
        for (int i = 0; i < 5; i++)
        {
            sonidos[i] = Resources.Load<AudioClip>("NotasCharango/Nota" + i);
            if (sonidos[i] == null) Debug.LogWarning("Falta audio de tecla " + i);
        }
    }
    public void Pulsar(int carril)
    {
        if (fuente != null && carril >= 0 && carril < sonidos.Length && sonidos[carril] != null)
            fuente.PlayOneShot(sonidos[carril], 0.62f);
    }
}
