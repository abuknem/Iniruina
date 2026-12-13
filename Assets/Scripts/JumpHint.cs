using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class JumpHint : MonoBehaviour
{
    [Header("When to appear")]
    public Transform player;              // leave empty and it finds your Player by itself
    public float appearDistance = 5f;     // how close the player must be (sideways) before it fades in

    [Header("Timing (seconds)")]
    public float fadeInTime = 1f;         // how long the fade in takes
    public float waitAfterJump = 1f;      // wait after the player presses Space
    public float fadeOutTime = 1.5f;      // how long the fade out takes

    private SpriteRenderer[] sprites;

    void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>();
        SetAlpha(0f); // invisible at the start
    }

    IEnumerator Start()
    {
        if (player == null)
        {
            var p = FindFirstObjectByType<Player>();
            if (p != null) player = p.transform;
        }

        // wait until the player is close enough
        while (player == null || Mathf.Abs(player.position.x - transform.position.x) > appearDistance)
            yield return null;

        // fade in
        yield return Fade(0f, 1f, fadeInTime);

        // wait until the player presses Space
        while (Keyboard.current == null || !Keyboard.current.spaceKey.wasPressedThisFrame)
            yield return null;

        // wait a bit, then fade out
        yield return new WaitForSeconds(waitAfterJump);
        yield return Fade(1f, 0f, fadeOutTime);

        gameObject.SetActive(false);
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
        foreach (var s in sprites)
        {
            Color c = s.color;
            c.a = a;
            s.color = c;
        }
    }

    // shows the trigger distance in the Scene view when the hint is selected
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 p = transform.position;
        Gizmos.DrawLine(p + Vector3.left * appearDistance + Vector3.up * 3f, p + Vector3.left * appearDistance + Vector3.down * 3f);
        Gizmos.DrawLine(p + Vector3.right * appearDistance + Vector3.up * 3f, p + Vector3.right * appearDistance + Vector3.down * 3f);
    }
}