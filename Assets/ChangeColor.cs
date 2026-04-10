using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    public GameObject model;

    public void ChangeColorNow()
    {
        // 🎲 Color aleatorio
        Color colorAleatorio = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.7f, 1f);

        // 🔥 Obtener TODOS los renderers del modelo
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();

        foreach (Renderer rend in renderers)
        {
            // ⚠️ Evitar errores si no tiene material
            if (rend.material != null)
            {
                rend.material.color = colorAleatorio;
            }
        }

        Debug.Log("Color cambiado en TODO Bonnie");
    }
}