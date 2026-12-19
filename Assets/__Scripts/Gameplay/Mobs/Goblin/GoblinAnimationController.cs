using PixelRPG.Animation;
using PixelRPG.Gameplay.Mobs.Sheep.AI;
using UnityEngine;

public class GoblinAnimationController : MoveableObjectAnimationController
{

    private GoblinAI _goblinAI;

    protected override void Awake()
    {
        Debug.Log("GoblinAnimationController Awake");

        base.Awake();

        _goblinAI = transform.parent.GetComponent<GoblinAI>();
    }




}

