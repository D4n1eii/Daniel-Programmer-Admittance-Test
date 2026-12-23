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
        IChoppable[] targets = _toolRange.GetTargets<IChoppable>();

        foreach (IChoppable target in targets)
        {
            target.Chop(50);
        }
    }
}