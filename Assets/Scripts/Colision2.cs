using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Colision2 : MonoBehaviour
{

    public UIManager uiManager;

    void OnCollisionEnter(Collision col)
    {
        if(col.gameObject.CompareTag("Finish"))
            {
                Debug.Log("Hubo colosion con la pared y se destruyo");
                Destroy(col.gameObject);

                uiManager.MostrarTexto();
            }
    }
}
