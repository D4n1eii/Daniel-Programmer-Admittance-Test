using PixelRPG.Gameplay.Movement;
using UnityEngine;

public class ShoveEffect : SpriteEffect , IDirectionalEffect
{

    private Rigidbody2D _mobRigidBody2D;
    [SerializeField] private float _duration = 0.2f;
    private CharacterMovement _movement;

    protected override void Awake()
    {
        base.Awake();
        _mobRigidBody2D = GetComponentInParent<Rigidbody2D>();
        _movement = GetComponentInParent<CharacterMovement>();
    }
    public void Trigger(Vector2 knockback)
    {
        if (_mobRigidBody2D == null) return;
        _mobRigidBody2D.linearVelocity = Vector2.zero; 
        
        _mobRigidBody2D.AddForce(knockback, ForceMode2D.Impulse);
        if (_movement != null) _movement.PauseForKnockback(_duration);
    }

}
