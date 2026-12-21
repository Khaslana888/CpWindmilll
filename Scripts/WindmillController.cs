using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class WindmillController : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Transform that holds the blades. It rotates around its own local Z axis.")]
    [SerializeField] private Transform blades;

    [Header("Rotation")]
    [Tooltip("Blade rotation speed in degrees per second while there is no gust.")]
    [Min(0f)]
    [SerializeField] private float baseRotationSpeed = 90f;

    [Header("Gust")]
    [Tooltip("Speed multiplier used while a gust is active. Repeated gusts never stack it.")]
    [Min(1f)]
    [SerializeField] private float gustSpeedMultiplier = 3f;

    [Tooltip("How long a gust lasts, in seconds. Pressing the gust key again restarts this timer.")]
    [Min(0.01f)]
    [SerializeField] private float gustDuration = 3f;

    public event Action GustStarted;

    public event Action GustEnded;

    private Coroutine gustRoutine;
    private bool isGustActive;

    public bool IsGustActive => isGustActive;

    public float BaseRotationSpeed => baseRotationSpeed;

    public float GustSpeedMultiplier => gustSpeedMultiplier;

    public float GustDuration => gustDuration;

    public float CurrentRotationSpeed =>
        baseRotationSpeed * (isGustActive ? gustSpeedMultiplier : 1f);

    private void Update()
    {
        if (blades == null)
        {
            return;
        }

        blades.Rotate(0f, 0f, CurrentRotationSpeed * Time.deltaTime, Space.Self);
    }

    public void TriggerGust()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        if (gustRoutine != null)
        {
            StopCoroutine(gustRoutine);
        }
        else
        {
            isGustActive = true;
            GustStarted?.Invoke();
        }

        gustRoutine = StartCoroutine(GustRoutine());
    }

    private IEnumerator GustRoutine()
    {
        yield return new WaitForSeconds(gustDuration);

        gustRoutine = null;
        isGustActive = false;
        GustEnded?.Invoke();
    }

    private void OnDisable()
    {
        if (gustRoutine != null)
        {
            StopCoroutine(gustRoutine);
            gustRoutine = null;
        }

        if (isGustActive)
        {
            isGustActive = false;
            GustEnded?.Invoke();
        }
    }

    private void OnValidate()
    {
        baseRotationSpeed = Mathf.Max(0f, baseRotationSpeed);
        gustSpeedMultiplier = Mathf.Max(1f, gustSpeedMultiplier);
        gustDuration = Mathf.Max(0.01f, gustDuration);
    }
}
