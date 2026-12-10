using UnityEngine;
using UnityEngine.InputSystem;

public class RopeCutInteraction : MonoBehaviour
{
    [Header("Rope")]
    [SerializeField] private Rigidbody2D segmentToCut;
    [SerializeField] private Rigidbody2D segmentAbove;

    [Header("Interaction")]
    [SerializeField] private float interactRange = 2f;
    [SerializeField] private string playerTag = "Player";

    private Transform player;
    private bool isCut;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag(playerTag);
        if (p != null) player = p.transform;
        else Debug.LogWarning($"No object with tag '{playerTag}' found.");
    }

    private void Update()
    {
        if (isCut || player == null || segmentToCut == null) return;
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

        float distance = Vector2.Distance(player.position, segmentToCut.position);
        if (distance > interactRange) return;

        CutRope();
    }

    private void CutRope()
    {
        bool removed = RemoveJointsBetween(segmentToCut, segmentAbove);
        removed |= RemoveJointsBetween(segmentAbove, segmentToCut);

        if (!removed)
        {
            Debug.LogWarning("No joint connecting the two segments was found.");
            return;
        }

        isCut = true;
        segmentToCut.WakeUp();
    }

    private static bool RemoveJointsBetween(Rigidbody2D owner, Rigidbody2D other)
    {
        if (owner == null || other == null) return false;

        bool removed = false;
        foreach (Joint2D joint in owner.GetComponents<Joint2D>())
        {
            if (joint.connectedBody == other)
            {
                Destroy(joint);
                removed = true;
            }
        }
        return removed;
    }
}
