using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

public class PlayerAxeBehavior : PlayerToolBehaviour
{
    public override ToolType ToolType => ToolType.Axe;


    private void Start()
    {
        Initialize();
    }

    public override void Use()
    {
        foreach (IChoppable target in _toolRange.GetTargets<IChoppable>())
        {
            target.Chop(50);
        }   
    }
}