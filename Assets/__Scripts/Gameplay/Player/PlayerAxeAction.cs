using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

public class PlayerAxeAction : PlayerToolBehaviour
{
    public override ToolType ToolType => ToolType.Axe;


    private void Start()
    {
        Initialize();
    }

    public override void Use()
    {
        Debug.Log("AXE CALLED");
        foreach (IChoppable target in _toolRange.GetTargets<IChoppable>())
        {
            Debug.Log("TARGET"+target);
            target.Chop(50);
        }
    }
}