using UnityEngine;

public class ParallaxLooping : MonoBehaviour
{
    [Header("Target & Parallax Setup")]
    [Tooltip("Drag your Main Camera here.")]
    public Transform cameraTransform;

    [Tooltip("How much this layer moves with the camera (0 = static background, 1 = moves fully with camera like UI).")]
    public float parallaxEffectMultiplier = 0.5f;

    [Header("Infinite Loop Setup")]
    [Tooltip("Width of one background sprite/tile in Unity world units.")]
    public float textureWidth;

    private Vector3 lastCameraPosition;

    private void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        lastCameraPosition = cameraTransform.position;

        if (textureWidth <= 0)
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                textureWidth = spriteRenderer.bounds.size.x;
            }
        }
    }

    private void LateUpdate()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;

        transform.position += new Vector3(deltaMovement.x * parallaxEffectMultiplier, deltaMovement.y * parallaxEffectMultiplier, 0);
        lastCameraPosition = cameraTransform.position;

        float cameraDistanceFromObject = cameraTransform.position.x - transform.position.x;

        if (cameraDistanceFromObject >= textureWidth)
        {
            transform.position += new Vector3(textureWidth * 2f, 0, 0);
        }
        else if (cameraDistanceFromObject <= -textureWidth)
        {
            transform.position -= new Vector3(textureWidth * 2f, 0, 0);
        }
    }
}
