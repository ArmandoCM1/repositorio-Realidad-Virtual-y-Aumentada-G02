using UnityEngine;
using Vuforia;

public class SpawnOnMarker : MonoBehaviour
{
    public ObserverBehaviour marcadorInicial;
    public GameObject model;
    public Move moveScript;

    private bool spawned = false;

    void Update()
    {
        if (!spawned &&
            (marcadorInicial.TargetStatus.Status == Status.TRACKED ||
             marcadorInicial.TargetStatus.Status == Status.EXTENDED_TRACKED))
        {
            model.transform.SetPositionAndRotation(
                marcadorInicial.transform.position,
                marcadorInicial.transform.rotation
            );

            spawned = true;

            moveScript.yaAparecio = true;

            Debug.Log("Bonnie apareció en Marcador1");
        }
    }
}