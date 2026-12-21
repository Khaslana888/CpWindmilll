using UnityEngine;

[DisallowMultipleComponent]
public class GustEventListener : MonoBehaviour
{
    [SerializeField] private WindmillController windmill;

    private bool subscribed;

    private void Awake()
    {
        if (windmill == null)
        {
            windmill = FindObjectOfType<WindmillController>();
        }
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (subscribed || windmill == null)
        {
            return;
        }

        windmill.GustStarted += HandleGustStarted;
        windmill.GustEnded += HandleGustEnded;
        subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!subscribed || windmill == null)
        {
            return;
        }

        windmill.GustStarted -= HandleGustStarted;
        windmill.GustEnded -= HandleGustEnded;
        subscribed = false;
    }

    private void HandleGustStarted()
    {
        Debug.Log("[GustEventListener] Gust started!", this);
    }

    private void HandleGustEnded()
    {
        Debug.Log("[GustEventListener] Gust ended.", this);
    }
}
