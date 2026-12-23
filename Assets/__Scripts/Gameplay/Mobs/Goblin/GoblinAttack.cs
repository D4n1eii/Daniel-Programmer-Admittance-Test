using UnityEngine;

public class GoblinAttack : GenericAttack<GoblinAttackRange>
{

    [SerializeField] private float _damage;

    public override void Attack()
    {
        base.Attack();
    }
}
