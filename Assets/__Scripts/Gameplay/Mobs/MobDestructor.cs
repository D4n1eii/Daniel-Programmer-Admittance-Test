using PixelRPG.Gameplay.Movement;
using UnityEngine;

[RequireComponent(typeof(CharacterMovement))]
public class MobDestructor : WorldObjectDestructor
{
    [SerializeField] private Animator _animator;
    private CharacterMovement _characterMovement;

    protected override void Awake()
    {
        base.Awake();
        _characterMovement = GetComponent<CharacterMovement>();
    }

    protected override void CleanUp()
    {
        if (_isCleaningUp) return;

        if (_characterMovement != null)
            _characterMovement.enabled = false;

        if (_animator != null)
            _animator.enabled = false;

        base.CleanUp();
    }
}
