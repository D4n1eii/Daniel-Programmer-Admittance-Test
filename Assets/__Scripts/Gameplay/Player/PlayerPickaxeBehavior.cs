using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

public class PlayerPickaxeBehavior : PlayerToolBehaviour
{
    public override ToolType ToolType => ToolType.Pickaxe;


    private void Start()
    {
        Initialize();
    }

    public override void Use()
    {

        IMineable[] targets = _toolRange.GetTargets<IMineable>();
        foreach (IMineable target in targets)
        {
            target.Mine(50);
        }
    }
}