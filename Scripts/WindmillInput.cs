using UnityEngine;

[DisallowMultipleComponent]
public class WindmillInput : MonoBehaviour
{
    [SerializeField] private WindmillController windmill;

    [Tooltip("Key that triggers a gust.")]
    [SerializeField] private KeyCode gustKey = KeyCode.G;

    private void Awake()
    {
        if (windmill == null)
        {
            windmill = FindObjectOfType<WindmillController>();
        }
    }

    private void Update()
    {
        if (windmill == null)
        {
            return;
        }

        if (Input.GetKeyDown(gustKey))
        {
            windmill.TriggerGust();
        }
    }
}
