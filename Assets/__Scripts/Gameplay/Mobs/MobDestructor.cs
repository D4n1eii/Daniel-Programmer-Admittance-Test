using PixelRPG.Gameplay.Movement;
using UnityEngine;

public class MobDestructor : WorldObjectDestructor
{
    private CharacterMovement _characterMovement;


    protected override void Awake()
    {
        base.Awake();
        _characterMovement = GetComponent<CharacterMovement>();
    }
       

    protected override void CleanUp()
    {
        _characterMovement.enabled = false;
        _animator.enabled = false;
        StartCoroutine(CleanUpCoroutine());
    }
}
