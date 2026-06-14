using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoElipse: MonoBehaviour
{
    public Transform objetoCentro;
    public float semiejeMayor = 3.0f;
    public float semiejeMenor = 2.0f;
    public float velocidad = 1.0f;
    private float angulo = 0.0f;

    void Update()

    {
        float posX = objetoCentro.position.x + semiejeMayor * Mathf.Cos(angulo);
        float posY = objetoCentro.position.y;
        float posZ = objetoCentro.position.z + semiejeMenor * Mathf.Sin(angulo);

        transform.position = new Vector3(posX, posY, posZ);

        angulo += velocidad * Time.deltaTime;

        if (angulo > 2 * Mathf.PI)
        {
            angulo = 0.0f;
        }       
    }
}


