using System.Collections;
using UnityEngine;
using TMPro;

public class EnemyDialogo : MonoBehaviour
{
    [Header("Configuración del diálogo")]
    public TMP_Text textoDialogo;

    [Header("Frases del enemigo")]
    public string[] frases =
    {
        "Eres inútil...",
        "Nadie te quiere",
        "No eres suficiente",
        "Fracasas demasiado",
        "No vales nada"
    };

    [Header("Tiempo")]
    public float tiempoEntreFrases = 5f;
    public float duracionFrase = 3f;

    void Start()
    {
        textoDialogo.gameObject.SetActive(false);

        StartCoroutine(MostrarFrases());
    }

    IEnumerator MostrarFrases()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(tiempoEntreFrases, tiempoEntreFrases + 5f)
            );

            int indice = Random.Range(0, frases.Length);

            textoDialogo.text = frases[indice];

            textoDialogo.gameObject.SetActive(true);

            yield return new WaitForSeconds(duracionFrase);

            textoDialogo.gameObject.SetActive(false);
        }
    }
}
