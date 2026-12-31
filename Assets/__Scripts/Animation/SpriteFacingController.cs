using UnityEngine;
public class SpriteFacingController : MonoBehaviour
{
    [SerializeField] protected SpriteRenderer _spriteRenderer;

    protected virtual void OnEnable() { }


    protected virtual void OnDisable() { }

    public void FaceDirection(float direction)
    {
        if (_spriteRenderer == null || Mathf.Approximately(direction, 0f))
            return;

        _spriteRenderer.flipX = direction < 0f;
    }
}
