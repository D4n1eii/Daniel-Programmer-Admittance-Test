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
                if (component.transform.root.GetComponent<GoldRock>())
                {
                    TextPopUpManager.RequestGoldMinePopUp(component.transform.position, amount);
                    target.Mine(amount);
                }
                else if (component.transform.root.GetComponent<Rock>())
                {
                    TextPopUpManager.RequestRockMinePopUp(component.transform.position, amount);

                    target.Mine(amount);
                }
            }
            
        }
    }
}