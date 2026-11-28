using UnityEngine;
using UnityEngine.SceneManagement;

public class ReiniciarJuego : MonoBehaviour
{
    public void VolverAJugar()
    {
        // Restaurar el Score al valor que tenía al entrar a la escena.
        if (SistemaScore.instancia != null)
        {
            SistemaScore.instancia.RestaurarScore();
        }

        // Reiniciar los corazones.
        if (SistemaCorazones.instancia != null)
        {
            SistemaCorazones.instancia.ReiniciarCorazones();
        }

        // Volver a cargar la escena actual.
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");

        SceneManager.LoadScene("Menu");
    }
}


