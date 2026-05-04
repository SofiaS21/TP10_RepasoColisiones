using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Colision : MonoBehaviour
{

    void OnCollisionEnter(Collision col)
        {
            if(col.gameObject.CompareTag("Finish"))
            {
                Debug.Log("Hubo colosion con la pequeña plataforma");
                Destroy(col.gameObject);

            }
        }
}
