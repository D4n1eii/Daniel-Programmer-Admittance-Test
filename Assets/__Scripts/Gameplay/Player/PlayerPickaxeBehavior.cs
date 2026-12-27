using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

public class PlayerPickaxeBehavior : PlayerToolBehaviour
{
    public override ToolType ToolType => ToolType.Pickaxe;


    private void Start()
    {
        Initialize();
    }

    public override void Use(float amount)
    {

        IMineable[] targets = _toolRange.GetTargets<IMineable>();
        foreach (IMineable target in targets)
        {
            if (target is Component component)
            {
                PopUpManager.RequestPopUp(PopUpType.Pickaxe, amount, component.transform.position);
            }
            target.Mine(amount);
        }
    }
}