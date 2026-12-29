using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

public class PlayerHammerBehavior : PlayerToolBehaviour
{
    public override ToolType ToolType => ToolType.Hammer;


    private void Start()
    {
        Initialize();
    }

    public override void Use(float amount)
    {
        IHammerable[] targets = _toolRange.GetTargets<IHammerable>();
        foreach (IHammerable target in targets)
        {
            if (target is Component component)
            {
                TextPopUpManager.RequestHammerPopUp(component.transform.position, amount);
            }
            target.Hammer(amount);
        }
    }
}