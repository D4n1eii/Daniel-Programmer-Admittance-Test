using PixelRPG.Gameplay.Mobs;
using System;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class PlayerToolRange : RangeContainer
{
    protected override void Start()
    {
        base.Start();
        _collider.isTrigger = true;
    }
}