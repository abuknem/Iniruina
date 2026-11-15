using UnityEngine;

public class UIHoverFloat : MonoBehaviour
{
    [Header("Floating Settings")]
    [Tooltip("How high the object floats up and down.")]
    [SerializeField] private float floatAmplitude = 10f;

    [Tooltip("The speed of the floating motion.")]
    [SerializeField] private float floatFrequency = 1.5f;

    [Tooltip("If checked, uses the object's initial position as the center. If unchecked, uses localPosition.")]
    [SerializeField] private bool useRectTransform = true;

    private Vector3 startPosition;
    private float randomOffset;

    void Start()
    {
        randomOffset = transform.position.x * 12.9898f + transform.position.y * 78.233f;

        if (useRectTransform && GetComponent<RectTransform>() != null)
        {
            startPosition = GetComponent<RectTransform>().anchoredPosition;
        }
        else
        {
            startPosition = transform.localPosition;
        }
    }

    void Update()
    {
        float sineWave = Mathf.Sin((Time.time + randomOffset) * floatFrequency) * floatAmplitude;

        if (useRectTransform && GetComponent<RectTransform>() != null)
        {
            RectTransform rect = GetComponent<RectTransform>();
            Vector2 newPos = startPosition;
            newPos.y += sineWave;
            rect.anchoredPosition = newPos;
        }
        else
        {
            Vector3 newPos = startPosition;
            newPos.y += sineWave;
            transform.localPosition = newPos;
        }
    }
}
