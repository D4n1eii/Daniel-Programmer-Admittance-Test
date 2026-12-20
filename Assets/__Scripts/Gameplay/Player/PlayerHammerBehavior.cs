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
        foreach (IHammerable target in _toolRange.GetTargets<IHammerable>())
        {
            target.Hammer(25);
        }
    }
}