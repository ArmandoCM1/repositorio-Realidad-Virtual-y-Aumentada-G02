using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomExtra : MonoBehaviour
{
    public GameObject[] extras;

    public void MostrarExtra()
    {
        // apagar todos
        for (int i = 0; i < extras.Length; i++)
        {
            extras[i].SetActive(false);
        }

        // elegir uno aleatorio
        int randomIndex = Random.Range(0, extras.Length);

        // activar uno
        extras[randomIndex].SetActive(true);
    }
}