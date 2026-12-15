using PixelRPG.Gameplay.Mobs;
using System.Drawing;
using UnityEngine;

public class PlayerToolRange : RangeContainer
{
    protected override void Start()
    {
        base.Start();
        _collider.isTrigger = true;
    }

    public Collider2D[] GetTargets()
    {
        return Physics2D.OverlapCircleAll(transform.position, Size);
    }
}