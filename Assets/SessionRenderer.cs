using UnityEngine;
using UnityEngine.UI;
public class SessionRenderer : MonoBehaviour
{
	public RectTransform[] outputs;
	public RectTransform group;
	public void Initialize(RenderTexture[] textures)
	{
		for (int i = 0; i < outputs.Length; ++i)
		{
			outputs[i].gameObject.SetActive(i < textures.Length);
			
		}
		for (int i = 0; i < textures.Length; ++i)
		{
			outputs[i].GetComponent<RawImage>().texture = textures[i];
		}
		RectTransform myRect = (RectTransform)transform;
		Vector2 groupSizeDelta = group.sizeDelta;
		groupSizeDelta.x = myRect.sizeDelta.x;
		groupSizeDelta.y = myRect.sizeDelta.x / textures.Length;
		if (groupSizeDelta.y > myRect.sizeDelta.y)
		{
			groupSizeDelta *= myRect.sizeDelta.y / groupSizeDelta.y;
		}
        // En 1P, dejar margen en los costados para que se vea el escenario
        // en lugar de ocupar toda la vista con las bandas negras del tablero.
        if (textures.Length == 1)
        {
            float ancho = Mathf.Max(1f, myRect.rect.width);
            float alto = Mathf.Max(1f, myRect.rect.height);
            float lado = Mathf.Min(ancho * .92f, alto * .94f);
            groupSizeDelta = new Vector2(lado, lado);
        }
        // En 2P reservar sitio para los dos marcadores responsivos.
        if (textures.Length == 2)
        {
            float ancho = Mathf.Max(1f, myRect.rect.width);
            float alto = Mathf.Max(1f, myRect.rect.height);
            float anchoPistas = ancho * 0.72f;
            float altoPistas = anchoPistas / 2f;
            if (altoPistas > alto * 0.86f)
            {
                float escala = alto * 0.86f / altoPistas;
                anchoPistas *= escala;
                altoPistas *= escala;
            }
            groupSizeDelta = new Vector2(anchoPistas, altoPistas);
        }
        group.anchoredPosition = Vector2.zero;
		group.sizeDelta = groupSizeDelta;
	}
}