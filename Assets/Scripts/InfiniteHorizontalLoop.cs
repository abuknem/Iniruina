using UnityEngine;

public class InfiniteHorizontalLoop : MonoBehaviour
{
    [Header("Two Side-by-Side UI Backgrounds")]
    [SerializeField] private RectTransform bgA;
    [SerializeField] private RectTransform bgB;

    [Header("Scroll Settings")]
    [Tooltip("Speed in UI pixels per second moving right-to-left.")]
    [SerializeField] private float scrollSpeed = 80f;

    [Tooltip("Optional tiny overlap (e.g. 0.5f) to prevent sub-pixel hairline seams.")]
    [SerializeField] private float overlapFix = 0.5f;

    private float _width;

    private void Start()
    {
        if (bgA == null || bgB == null)
        {
            Debug.LogWarning("Assign both bgA and bgB on InfiniteHorizontalLoop!", this);
            enabled = false;
            return;
        }

        _width = bgA.rect.width;

        bgA.anchoredPosition = new Vector2(0f, bgA.anchoredPosition.y);
        bgB.anchoredPosition = new Vector2(_width - overlapFix, bgB.anchoredPosition.y);
    }

    private void Update()
    {
        if (_width <= 0f) return;

        float deltaMove = scrollSpeed * Time.unscaledDeltaTime;

        MoveAndWrap(bgA, bgB, deltaMove);
        MoveAndWrap(bgB, bgA, deltaMove);
    }

    private void MoveAndWrap(RectTransform current, RectTransform other, float deltaMove)
    {
        Vector2 pos = current.anchoredPosition;
        pos.x -= deltaMove;

        if (pos.x <= -_width)
        {
            pos.x = other.anchoredPosition.x + _width - overlapFix;
        }

        current.anchoredPosition = pos;
    }
}
