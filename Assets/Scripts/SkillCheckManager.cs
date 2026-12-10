
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class SkillCheckManager : MonoBehaviour, IPointerDownHandler
{
    [Header("Referencias de UI")]
    [SerializeField] private GameObject skillCheckPanel;
    [SerializeField] private RectTransform indicator;
    [SerializeField] private RectTransform targetZone;
    [SerializeField] private RectTransform backgroundBar;

    [Header("Configuración")]
    [SerializeField] private float indicatorSpeed = 350f;
    [SerializeField] private float noiseRadiusOnFail = 8f;
    [SerializeField] private float minWaitBetweenChecks = 2f;
    [SerializeField] private float maxWaitBetweenChecks = 4f;
    [SerializeField] private float skillCheckTime = 5f;

    private bool isRunning = false;
    private bool isHidingLoopActive = false;

    private float direction = 1f;
    private float minX, maxX;
    private float skillCheckTimer;

    private Transform playerTransform;
    private StealthHiding currentStealthHiding;

    void Awake()
    {
        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);
    }

    void Start()
    {
        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);

        if (backgroundBar != null)
        {
            float barWidth = backgroundBar.rect.width;
            minX = -barWidth / 2f;
            maxX = barWidth / 2f;
        }
    }

    void Update()
    {
        // Detener el bucle si el jugador sale del escondite
        if (isHidingLoopActive &&
            currentStealthHiding != null &&
            !currentStealthHiding.IsHidden)
        {
            StopHidingLoop();
        }

        if (!isRunning) return;

        // Contador del tiempo límite
        skillCheckTimer -= Time.deltaTime;

        if (skillCheckTimer <= 0f)
        {
            Debug.Log("¡Tiempo agotado! Skillcheck fallido.");
            EvaluateSkillCheck(true);
            return;
        }

        // Mover el indicador
        float movement =
            indicatorSpeed * direction * Time.deltaTime;

        indicator.anchoredPosition +=
            new Vector2(movement, 0f);

        // Cambiar dirección al llegar a los extremos
        if (indicator.anchoredPosition.x >= maxX)
        {
            indicator.anchoredPosition =
                new Vector2(maxX, indicator.anchoredPosition.y);

            direction = -1f;
        }
        else if (indicator.anchoredPosition.x <= minX)
        {
            indicator.anchoredPosition =
                new Vector2(minX, indicator.anchoredPosition.y);

            direction = 1f;
        }
    }

    public void StartSkillCheck(Transform player)
    {
        playerTransform = player;
        currentStealthHiding =
            player.GetComponent<StealthHiding>();

        if (!isHidingLoopActive)
        {
            isHidingLoopActive = true;
            StartCoroutine(SkillCheckLoop());
        }
    }

    private IEnumerator SkillCheckLoop()
    {
        while (currentStealthHiding != null &&
               currentStealthHiding.IsHidden)
        {
            float waitTime = Random.Range(
                minWaitBetweenChecks,
                maxWaitBetweenChecks
            );

            yield return new WaitForSeconds(waitTime);

            if (!currentStealthHiding.IsHidden)
                break;

            TriggerSingleSkillCheck();

            yield return new WaitWhile(() => isRunning);
        }

        isHidingLoopActive = false;
    }

    private void TriggerSingleSkillCheck()
    {
        isRunning = true;
        direction = 1f;

        // Reiniciar el temporizador
        skillCheckTimer = skillCheckTime;

        if (indicator != null)
        {
            indicator.anchoredPosition =
                new Vector2(minX, indicator.anchoredPosition.y);
        }

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(true);

        RandomizeTargetZone();
    }

    private void RandomizeTargetZone()
    {
        if (targetZone != null && backgroundBar != null)
        {
            float barWidth = backgroundBar.rect.width;
            float zoneWidth = targetZone.rect.width;

            float randomX = Random.Range(
                -barWidth / 2f + zoneWidth,
                barWidth / 2f - zoneWidth
            );

            targetZone.anchoredPosition =
                new Vector2(randomX, targetZone.anchoredPosition.y);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isRunning) return;

        EvaluateSkillCheck();
    }

    private void EvaluateSkillCheck(bool timedOut = false)
    {
        isRunning = false;

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);

        float indicatorX = indicator.anchoredPosition.x;

        float targetMin =
            targetZone.anchoredPosition.x -
            (targetZone.rect.width / 2f);

        float targetMax =
            targetZone.anchoredPosition.x +
            (targetZone.rect.width / 2f);

        bool success = !timedOut &&
                       indicatorX >= targetMin &&
                       indicatorX <= targetMax;

        if (success)
        {
            Debug.Log("¡Skillcheck EXITOSO! Sigues oculto en silencio.");
        }
        else
        {
            Debug.Log("¡Skillcheck FALLIDO! Haciendo ruido...");

            if (playerTransform != null)
            {
                SistemaRuido.EmitirRuido(
                    playerTransform.position,
                    noiseRadiusOnFail
                );
            }
        }
    }

    private void StopHidingLoop()
    {
        isHidingLoopActive = false;
        isRunning = false;

        StopAllCoroutines();

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);
    }
}
