using PixelRPG.Gameplay.Player;
using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;


public class PlayerAttack : GenericAttack<PlayerToolRange>
{
  
    [SerializeField] private PlayerToolSelector _toolSelector;


    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
    }
    protected override void OnDisable()
    {
        base.OnDisable();
    }

    protected override void OnAttackCooldown()
    {
        base.OnAttackCooldown();
    }

    public override void Attack()
    {
        if (_toolSelector.EquippedTool != ToolType.Knife) return;
        base.Attack();
    }

}
