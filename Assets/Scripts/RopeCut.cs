using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RopeCut : MonoBehaviour
{
    [Header("What to cut")]
    [Tooltip("Which segment gets removed: 5 means Rope_Physical_5")]
    public int cutIndex = 5;

    [Tooltip("The log that hangs on the rope. Drag log1 here.")]
    public Rigidbody2D logBody;

    [Header("Interaction")]
    public Transform player;              // leave empty and it finds your Player by itself
    public float cutDistance = 2.5f;      // how close the player must be to the cut point

    [Tooltip("Optional: drag an object here to move the cut zone somewhere else. Empty = the segment itself.")]
    public Transform cutPointOverride;

    [Header("Where the log ends up")]
    [Tooltip("An empty object. The log tips over until it lies exactly where this object is (position AND rotation). Right-click this component's title -> Create FinalPose.")]
    public Transform finalPose;
    [Tooltip("How long the log takes to fall, in seconds.")]
    public float fallTime = 1.4f;
    [Tooltip("1 = constant speed, 2 = speeds up like a falling tree, 3 = even more.")]
    public float acceleration = 2f;
    [Tooltip("Small bounce when it lands, in degrees. 0 = none.")]
    public float settleBounce = 3f;
    [Tooltip("Cut the log loose from the rope so the rope doesn't drag it.")]
    public bool releaseLogFromRope = true;

    [Header("Backup push (only used when there is no Final Pose)")]
    public Vector2 pushDirection = Vector2.right;
    public float pushSpeed = 3f;

    [Header("Glow when the player is in the zone")]
    public Color glowColor = Color.white;
    [Range(0f, 1f)] public float glowBrightness = 0.5f;
    public float glowRadius = 2.2f;       // how far the glow spreads around the rope
    public float glowPulseSpeed = 3f;
    public float glowFadeSpeed = 3f;

    private Transform segment;
    private bool cut;
    private SpriteRenderer[] glows;
    private float glowAmount;

    void Awake()
    {
        segment = transform.Find("Rope_Physical_" + cutIndex);
        if (segment == null)
            Debug.LogWarning("RopeCut: couldn't find Rope_Physical_" + cutIndex + " under " + name);

        if (logBody == null)
        {
            Transform box = transform.Find("Box");
            if (box != null) logBody = box.GetComponent<Rigidbody2D>();
        }
        if (logBody == null)
            Debug.LogWarning("RopeCut: no Log Body set. Drag your log into the Log Body slot.");

        // find an object called FinalPose by itself if the slot is empty
        if (finalPose == null)
        {
            GameObject f = GameObject.Find("FinalPose");
            if (f != null) finalPose = f.transform;
        }
        if (finalPose == null)
            Debug.LogWarning("RopeCut: no Final Pose set, the log will just get pushed. Right-click the Rope Cut title and choose 'Create FinalPose'.");

        // Kinematic = the log stays exactly where it is (like static), but we never have to
        // switch its body type later, which avoids a hitch. Interpolate = smooth movement.
        if (logBody != null)
        {
            logBody.bodyType = RigidbodyType2D.Kinematic;
            logBody.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        CreateGlow();
    }

    void Start()
    {
        if (player == null)
        {
            var p = FindFirstObjectByType<Player>();
            if (p != null) player = p.transform;
        }
    }

    Vector3 CutPoint()
    {
        if (cutPointOverride != null) return cutPointOverride.position;
        if (segment != null) return segment.position;
        return transform.position;
    }

    void Update()
    {
        if (player == null || Keyboard.current == null) return;

        bool close = !cut && Vector2.Distance(player.position, CutPoint()) <= cutDistance;

        UpdateGlow(close);

        if (close && Keyboard.current.eKey.wasPressedThisFrame)
            Cut();
    }

    void Cut()
    {
        cut = true;

        // remove the chosen rope piece and every joint that touches it
        if (segment != null)
        {
            Rigidbody2D segRb = segment.GetComponent<Rigidbody2D>();

            foreach (var j in GetComponentsInChildren<Joint2D>())
                if (j.gameObject == segment.gameObject || (segRb != null && j.connectedBody == segRb))
                    Destroy(j);

            if (logBody != null)
                foreach (var j in logBody.GetComponents<Joint2D>())
                    if (segRb != null && j.connectedBody == segRb)
                        Destroy(j);

            Destroy(segment.gameObject);
        }

        if (logBody == null) return;

        // let go of the rope completely
        if (releaseLogFromRope)
        {
            foreach (var j in logBody.GetComponents<Joint2D>())
                Destroy(j);
            foreach (var j in GetComponentsInChildren<Joint2D>())
                if (j.connectedBody == logBody)
                    Destroy(j);
        }

        if (finalPose != null)
        {
            StartCoroutine(Topple());
        }
        else
        {
            // backup: plain physics push
            logBody.bodyType = RigidbodyType2D.Dynamic;
            logBody.linearVelocity = pushDirection.normalized * pushSpeed;
        }
    }

    // the log tips over and lands exactly on the Final Pose (no physics, so mass doesn't matter)
    IEnumerator Topple()
    {
        Vector2 startPos = logBody.position;
        float startRot = logBody.rotation;
        Vector2 endPos = finalPose.position;
        float delta = Mathf.DeltaAngle(startRot, finalPose.eulerAngles.z);
        float finalRot = startRot + delta;
        float dir = delta >= 0f ? 1f : -1f;

        float T = Mathf.Max(fallTime, 0.1f);
        float t = 0f;
        while (t < T)
        {
            yield return new WaitForFixedUpdate();
            t += Time.fixedDeltaTime;
            float u = Mathf.Clamp01(t / T);
            float e = Mathf.Pow(u, Mathf.Max(acceleration, 1f));
            logBody.MovePosition(Vector2.Lerp(startPos, endPos, e));
            logBody.MoveRotation(startRot + delta * e);
        }

        // small bounce when it hits
        float bounceTime = 0.35f;
        t = 0f;
        while (t < bounceTime && settleBounce > 0f)
        {
            yield return new WaitForFixedUpdate();
            t += Time.fixedDeltaTime;
            float u = Mathf.Clamp01(t / bounceTime);
            float off = -dir * settleBounce * Mathf.Sin(u * Mathf.PI * 2f) * (1f - u);
            logBody.MoveRotation(finalRot + off);
        }

        logBody.MovePosition(endPos);
        logBody.MoveRotation(finalRot);
        // it stays kinematic, so it just stays where it landed
    }

    // ---------------- glow ----------------

    void CreateGlow()
    {
        Sprite blob = MakeGlowSprite();

        // unlit material, so the lighting can never darken the glow
        Shader sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        Material mat = new Material(sh);

        var list = new List<SpriteRenderer>();

        foreach (Transform child in transform)
        {
            if (!child.name.StartsWith("Rope_Physical")) continue;

            var go = new GameObject("Glow");
            go.transform.SetParent(child, false);

            Vector3 s = child.lossyScale;
            go.transform.localScale = new Vector3(
                glowRadius / Mathf.Max(Mathf.Abs(s.x), 0.0001f),
                glowRadius / Mathf.Max(Mathf.Abs(s.y), 0.0001f), 1f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = blob;
            sr.sharedMaterial = mat;
            sr.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0f);

            // draw it just in front of the rope
            var ropeSr = child.GetComponentInChildren<SpriteRenderer>();
            if (ropeSr != null)
            {
                sr.sortingLayerID = ropeSr.sortingLayerID;
                sr.sortingOrder = ropeSr.sortingOrder + 1;
            }
            list.Add(sr);
        }
        glows = list.ToArray();
    }

    void UpdateGlow(bool inZone)
    {
        if (glows == null) return;

        glowAmount = Mathf.MoveTowards(glowAmount, inZone ? 1f : 0f, glowFadeSpeed * Time.deltaTime);
        float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * glowPulseSpeed);
        float a = glowAmount * glowBrightness * pulse;

        foreach (var sr in glows)
            if (sr != null)
                sr.color = new Color(glowColor.r, glowColor.g, glowColor.b, a);
    }

    Sprite MakeGlowSprite()
    {
        int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        Vector2 c = new Vector2(size / 2f - 0.5f, size / 2f - 0.5f);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c) / (size / 2f);
                float a = Mathf.Clamp01(1f - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    // ---------------- editor helpers ----------------

    [ContextMenu("Create FinalPose")]
    void CreateFinalPose()
    {
        if (logBody == null)
        {
            Debug.LogWarning("Drag your log into the Log Body slot first.");
            return;
        }
        var go = new GameObject("FinalPose");
        go.transform.SetPositionAndRotation(logBody.transform.position, logBody.transform.rotation);
        finalPose = go.transform;
#if UNITY_EDITOR
        UnityEditor.Undo.RegisterCreatedObjectUndo(go, "Create FinalPose");
        UnityEditor.Selection.activeGameObject = go;
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    // magenta box = where the log will end up
    void OnDrawGizmos()
    {
        if (finalPose == null || logBody == null) return;

        Vector3 size, center;
        var sr = logBody.GetComponentInChildren<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            Vector3 ls = sr.transform.lossyScale;
            size = Vector3.Scale(sr.sprite.bounds.size, new Vector3(Mathf.Abs(ls.x), Mathf.Abs(ls.y), 1f));
            center = Vector3.Scale(sr.sprite.bounds.center, new Vector3(ls.x, ls.y, 1f));
        }
        else
        {
            Collider2D col = logBody.GetComponentInChildren<Collider2D>();
            if (col == null) return;
            size = col.bounds.size;
            center = Vector3.zero;
        }

        Gizmos.color = Color.magenta;
        Gizmos.matrix = Matrix4x4.TRS(finalPose.position, finalPose.rotation, Vector3.one);
        Gizmos.DrawWireCube(center, size);
        Gizmos.matrix = Matrix4x4.identity;
    }

    void OnDrawGizmosSelected()
    {
        Transform seg = transform.Find("Rope_Physical_" + cutIndex);
        Vector3 p = cutPointOverride != null ? cutPointOverride.position : (seg != null ? seg.position : transform.position);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(p, cutDistance);
    }
}