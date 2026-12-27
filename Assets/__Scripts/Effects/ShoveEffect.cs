using PixelRPG.Gameplay.Movement;
using UnityEngine;

public class ShoveEffect : MonoBehaviour , IDirectionalEffect
{

    [SerializeField] private Rigidbody2D _mobRigidBody2D;
    [SerializeField] private float _duration = 0.2f;
    [SerializeField] private CharacterMovement _movement;

    public void Trigger(Vector2 knockback)
    {
        if (_mobRigidBody2D == null || _mobRigidBody2D.mass <= 0.001f) return;

        _mobRigidBody2D.linearVelocity = Vector2.zero;
        _mobRigidBody2D.AddForce(knockback, ForceMode2D.Impulse);
        Debug.Log("Shoving");

        if (_movement != null)
            _movement.PauseForKnockback(_duration); 
    }

}
