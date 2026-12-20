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
        foreach (IMineable target in _toolRange.GetTargets<IMineable>())
        {
            target.Mine(50);
        }
    }
}