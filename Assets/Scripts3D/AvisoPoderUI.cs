
using UnityEngine;
using TMPro;

public class AvisoPoderUI : MonoBehaviour
{
    public TextMeshProUGUI avisoTexto;

    void Update()
    {
        if (ScoreManager.Instance == null || avisoTexto == null)
            return;

        ScoreManager score = ScoreManager.Instance;

        if (score.poderActivo)
        {
            avisoTexto.gameObject.SetActive(true);
            avisoTexto.text = "¡ENERGIA ANDINA ACTIVADA!\nPUNTOS x2";
            avisoTexto.color = Color.yellow;
        }
        else if (score.energiaAndina >= score.energiaMinima)
        {
            avisoTexto.gameObject.SetActive(true);
            avisoTexto.text = "¡PRESIONA ESPACIO!\nPODER DISPONIBLE";
            avisoTexto.color = Color.cyan;
        }
        else
        {
            avisoTexto.gameObject.SetActive(false);
        }
    }
}
