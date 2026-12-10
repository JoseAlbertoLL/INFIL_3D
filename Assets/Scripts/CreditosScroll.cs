
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CreditosScroll : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float velocidad = 50f;
    [SerializeField] private float esperaAntesDelMenu = 3f;
    [SerializeField] private string nombreEscenaMenu = "MainMenu";

    [Header("Fundido de entrada")]
    [SerializeField] private CanvasGroup grupoCreditos;
    [SerializeField] private float duracionFundido = 2f;

    private RectTransform rectTransform;
    private RectTransform contenedor;
    private bool creditosTerminados;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        contenedor = rectTransform.parent as RectTransform;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        grupoCreditos.alpha = 0f;
        StartCoroutine(FundidoEntrada());
    }

    private IEnumerator FundidoEntrada()
    {
        float tiempo = 0f;

        while (tiempo < duracionFundido)
        {
            tiempo += Time.deltaTime;
            grupoCreditos.alpha = Mathf.Clamp01(tiempo / duracionFundido);

            yield return null;
        }

        grupoCreditos.alpha = 1f;
    }

  
    private void Update()
    {
        if (creditosTerminados)
            return;

        rectTransform.anchoredPosition +=
            Vector2.up * velocidad * Time.deltaTime;

        RectTransform contenedor =
            rectTransform.parent as RectTransform;

        Vector3[] esquinas = new Vector3[4];
        rectTransform.GetWorldCorners(esquinas);

        // Esquina inferior izquierda del texto,
        // convertida al espacio local del contenedor.
        Vector3 esquinaInferior =
            contenedor.InverseTransformPoint(esquinas[0]);

        if (esquinaInferior.y >= contenedor.rect.yMax)
        {
            creditosTerminados = true;
            StartCoroutine(VolverAlMenu());
        }
    }


    private IEnumerator VolverAlMenu()
    {
        yield return new WaitForSeconds(esperaAntesDelMenu);

        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaMenu);
    }
}
