using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

public class PlayerAxeBehavior : PlayerToolBehaviour
{
    public override ToolType ToolType => ToolType.Axe;


    private void Start()
    {
        Initialize();
    }

    public override void Use(float amount)
    {
        IChoppable[] targets = _toolRange.GetTargets<IChoppable>();

        foreach (IChoppable target in targets)
        {
            if (target is Component component)
            {
                PopUpManager.RequestPopUp(PopUpType.Work, amount, component.transform.position);
            }
            target.Chop(amount);
        }
    }
}