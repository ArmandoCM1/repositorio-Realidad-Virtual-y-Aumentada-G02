using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public GameObject model;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ChangeColor()
    {
        Color colorAleatorio = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.7f, 1f);
        model.GetComponent<Renderer>().material.color = colorAleatorio;
    }
}
