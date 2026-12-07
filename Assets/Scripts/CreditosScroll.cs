
using UnityEngine;

public class CreditosScroll : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float velocidad = 50f;

    private RectTransform rectTransform;

    private void Awake()
    {
        Time.timeScale = 1f;
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        rectTransform.anchoredPosition +=
            Vector2.up * velocidad * Time.unscaledDeltaTime;
    }
}

