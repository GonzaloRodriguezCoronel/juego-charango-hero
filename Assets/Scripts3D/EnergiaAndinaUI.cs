
using UnityEngine;
using UnityEngine.UI;

public class EnergiaAndinaUI : MonoBehaviour
{
    [Header("Barra de energia")]
    public Image rellenoEnergia;

    [Header("Colores")]
    public Color colorNormal = Color.cyan;
    public Color colorActivo = Color.yellow;

    void Update()
    {
        if (ScoreManager.Instance == null ||
            rellenoEnergia == null)
        {
            return;
        }

        // Mostrar cantidad de energia (0 a 100)
        rellenoEnergia.fillAmount =
            ScoreManager.Instance.energiaAndina / 100f;

        // Cambiar color cuando se active el poder
        if (ScoreManager.Instance.poderActivo)
        {
            rellenoEnergia.color = colorActivo;
        }
        else
        {
            rellenoEnergia.color = colorNormal;
        }
    }
}
