using UnityEngine;

public class ImpactoCorazon : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D otro)
    {
        // Detectar enemigos normales.
        EnemigoCorazones enemigo = otro.GetComponent<EnemigoCorazones>();

        if (enemigo == null)
        {
            enemigo = otro.GetComponentInParent<EnemigoCorazones>();
        }

        if (enemigo != null)
        {
            enemigo.RecibirImpacto();
            Destroy(gameObject);
            return;
        }

        // Detectar al monstruo final.
        VidaMonstruo monstruo = otro.GetComponent<VidaMonstruo>();

        if (monstruo == null)
        {
            monstruo = otro.GetComponentInParent<VidaMonstruo>();
        }

        if (monstruo != null)
        {
            monstruo.RecibirImpacto();
            Destroy(gameObject);
        }
    }
}

