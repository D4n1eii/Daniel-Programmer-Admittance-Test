using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

public class PlayerHammerBehavior : PlayerToolBehaviour
{
    public override ToolType ToolType => ToolType.Hammer;


    private void Start()
    {
        Initialize();
    }

    public override void Use()
    {

        IHammerable[] targets = _toolRange.GetTargets<IHammerable>();
        foreach (IHammerable target in targets)
        {
            target.Hammer(50);
        }
    }
}