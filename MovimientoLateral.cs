using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoLateral: MonoBehaviour
{
    public float velocidad = 5.0f;
    public float distancia = 2.0f;

    private Vector3 puntoInicial;
    private Vector3 puntoFinal;
    private bool moviendoseAdelante = true;

    void Start()
    {
        puntoInicial = transform.position;
        puntoFinal = puntoInicial + Vector3.right * distancia;
    }

    void Update()
    {
        Vector3 nuevaPosicion = Vector3.MoveTowards(transform.position, moviendoseAdelante ? puntoFinal : puntoInicial, velocidad * Time.deltaTime);
        transform.position = nuevaPosicion;

        if (Vector3.Distance(transform.position, puntoFinal) < 0.01f)
        {
            moviendoseAdelante = false;
        }

        else if (Vector3.Distance(transform.position, puntoInicial) < 0.01f)
        {
            moviendoseAdelante = true;
        }
    }
}