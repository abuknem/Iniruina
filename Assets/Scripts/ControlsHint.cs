using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ControlsHint : MonoBehaviour
{
    [Header("Timing (seconds)")]
    public float startDelay = 2f;       // wait before the fade in starts
    public float fadeInTime = 1f;       // how long the fade in takes
    public float waitAfterKeys = 1f;    // wait after the player has pressed both A and D
    public float fadeOutTime = 1.5f;      // how slowly it fades away

    private CanvasGroup group;
    private SpriteRenderer[] sprites;
    private bool pressedLeft, pressedRight;

    void Awake()
    {
        // UI image -> use a CanvasGroup (added automatically)
        group = GetComponent<CanvasGroup>();
        if (group == null && GetComponentInChildren<Graphic>() != null)
            group = gameObject.AddComponent<CanvasGroup>();

        // world sprite -> use the SpriteRenderers
        if (group == null)
            sprites = GetComponentsInChildren<SpriteRenderer>();

        SetAlpha(0f); // invisible at the start
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(startDelay);

        // fade in
        yield return Fade(0f, 1f, fadeInTime);

        // wait until the player has pressed both left and right at least once
        while (!(pressedLeft && pressedRight))
            yield return null;

        // wait a bit, then fade out slowly
        yield return new WaitForSeconds(waitAfterKeys);
        yield return Fade(1f, 0f, fadeOutTime);

        gameObject.SetActive(false);
    }

    void Update()
    {
        // remember which keys the player has pressed
        if (Keyboard.current == null) return;

        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
            pressedLeft = true;
        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
            pressedRight = true;
    }

    IEnumerator Fade(float from, float to, float time)
    {
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            SetAlpha(Mathf.Lerp(from, to, t / time));
            yield return null;
        }
        SetAlpha(to);
    }

    void SetAlpha(float a)
    {
        if (group != null)
        {
            group.alpha = a;
        }
        else if (sprites != null)
        {
            foreach (var s in sprites)
            {
                Color c = s.color;
                c.a = a;
                s.color = c;
            }
        }
    }
}