
using UnityEngine;

public class RecolectarCorazon : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D otro)
    {
        Debug.Log("Objeto: " + otro.name + " | Tag: " + otro.tag);

        if (otro.CompareTag("Player"))
        {
            if (SistemaCorazones.instancia != null)
            {
                Debug.Log("SistemaCorazones encontrado. Agregando corazón.");

                SistemaCorazones.instancia.AgregarCorazon();
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("SistemaCorazones.instancia es NULL.");
            }
        }
    }
}


