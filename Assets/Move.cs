using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;

public class Move : MonoBehaviour
{
    public GameObject model;

    public float speed = 1.0f;
    public bool yaAparecio = false;

    private bool isMoving = false;
    private ObserverBehaviour currentTarget = null;

    // MARCADORES DE HISTORIA
    public ObserverBehaviour marcador2;
    public ObserverBehaviour marcador3;
    public ObserverBehaviour marcador4;
    public ObserverBehaviour marcador5;

    // OBJETOS
    public GameObject freddy;
    public GameObject chica;
    public GameObject guitarra;

    // CONTROL HISTORIA
    public int pasoHistoria = 0;

    void Update()
    {
        if (!yaAparecio) return;

        if (!isMoving)
        {
            ObserverBehaviour target = GetNextDetectedTarget();

            if (target != null)
            {
                currentTarget = target;
                StartCoroutine(MoveModel(target));
            }
        }
    }

    private IEnumerator MoveModel(ObserverBehaviour target)
    {
        isMoving = true;

        Vector3 startPosition = model.transform.position;
        Vector3 fixedTargetPosition = target.transform.position;

        float journey = 0;

        while (journey <= 1f)
        {
            journey += Time.deltaTime * speed;

            model.transform.position = Vector3.Lerp(
                startPosition,
                fixedTargetPosition,
                journey
            );

            yield return null;
        }

        model.transform.position = fixedTargetPosition;

        Debug.Log("Llegó a: " + target.name);

        // 🔥 EVENTO
        ActivarEvento(target.name);

        // 🔥 AVANZAR HISTORIA
        pasoHistoria++;

        yield return new WaitForSeconds(1.5f);

        isMoving = false;
    }

    private ObserverBehaviour GetNextDetectedTarget()
    {
        ObserverBehaviour target = null;

        switch (pasoHistoria)
        {
            case 0:
                target = marcador2;
                break;

            case 1:
                target = marcador3;
                break;

            case 2:
                target = marcador4;
                break;

            case 3:
                target = marcador5;
                break;
        }

        if (target != null && IsTracked(target))
            return target;

        return null;
    }

    private bool IsTracked(ObserverBehaviour target)
    {
        return target != null &&
               (target.TargetStatus.Status == Status.TRACKED ||
                target.TargetStatus.Status == Status.EXTENDED_TRACKED);
    }

    void ActivarEvento(string nombreMarcador)
    {
        switch (nombreMarcador)
        {
            case "Marcador2":
                freddy.SetActive(true);
                break;

            case "Marcador3":
                chica.SetActive(true);
                break;

            case "Marcador4":
                guitarra.SetActive(true);
                break;

            case "Marcador5":
                Debug.Log("FINAL - PERDISTE");

                freddy.SetActive(true);
                chica.SetActive(true);
                guitarra.SetActive(true);
                break;
        }
    }
}