using UnityEngine;

public class InfiniteLoop : MonoBehaviour
{
    [Header("Loop Settings")]
    [Tooltip("Rychlost, jakou objekt stoupá nahoru.")]
    [SerializeField] private float speed = 50f;

    [Tooltip("Y-souøadnice, pøi které objekt zmizí a teleportuje se dolù.")]
    [SerializeField] private float topLimit = 400f;

    [Tooltip("Y-souøadnice, kam se objekt vrátí, když dosáhne vrcholu.")]
    [SerializeField] private float bottomLimit = -400f;

    private RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (rectTransform == null) return;

        // Posunujeme objekt smìrem nahoru
        Vector2 pos = rectTransform.anchoredPosition;
        pos.y += speed * Time.deltaTime;

        // Když pøekroèí horní limit, teleportujeme ho dolù
        if (pos.y >= topLimit)
        {
            float excess = pos.y - topLimit; // Zachováme plynulost pøechodu
            pos.y = bottomLimit + excess;
        }

        rectTransform.anchoredPosition = pos;
    }
}
