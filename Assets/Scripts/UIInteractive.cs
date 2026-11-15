using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class UIInteractive : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Hover Settings")]
    [SerializeField] private float hoverScaleMultiplier = 1.15f;
    [SerializeField] private float scaleSpeed = 10f;

    [Header("Click Event")]
    public UnityEvent onClick;

    private Vector3 baseScale;
    private Vector3 targetScale;
    private bool isChangingScene = false;

    void Start()
    {
        baseScale = transform.localScale;
        targetScale = baseScale;
    }

    void Update()
    {
        if (isChangingScene) return;

        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isChangingScene) return;
        targetScale = baseScale * hoverScaleMultiplier;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isChangingScene) return;
        targetScale = baseScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        onClick.Invoke();
    }

    public void LoadScene(string sceneName)
    {
        isChangingScene = true;
        SceneManager.LoadScene(sceneName);
    }
    public void QuitGame()
    {
        if (isChangingScene) return;
        Application.Quit();
    }
}