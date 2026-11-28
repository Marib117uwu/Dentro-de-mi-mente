using UnityEngine;

public class EnemigoCorazones : MonoBehaviour
{
    [Header("Resistencia")]
    public int impactosNecesarios = 2;
    private int impactosRecibidos = 0;

    [Header("Puntos")]
    public int puntosAlEliminar = 100;

    public void RecibirImpacto()
    {
        impactosRecibidos++;

        Debug.Log("Enemigo recibió un corazón: " + impactosRecibidos);

        if (impactosRecibidos >= impactosNecesarios)
        {
            EliminarEnemigo();
        }
    }

    private void EliminarEnemigo()
    {
        if (SistemaScore.instancia != null)
        {
            SistemaScore.instancia.SumarPuntos(puntosAlEliminar);
        }

        Destroy(gameObject);
    }
}

