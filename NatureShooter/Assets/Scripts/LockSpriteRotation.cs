using UnityEngine;

public class LockSpriteRotation : MonoBehaviour
{
    private Quaternion fixedRotation;

    void Awake()
    {
        // Stores the initial world rotation of the sprite
        fixedRotation = transform.rotation;
    }

    void LateUpdate()
    {
        // Overrides the parent's rotation every frame
        transform.rotation = fixedRotation;
    }
}
