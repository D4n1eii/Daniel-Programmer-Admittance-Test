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

    public T[] GetTargets<T>() where T : class
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            transform.position,
            Size
        );
        foreach(Collider2D coll in colliders)
        {
            Debug.Log(coll.name);
        }

        List<T> targets = new List<T>();

        foreach (Collider2D collider in colliders)
        {

            T target = collider.GetComponent<T>();
            if (target != null)
                targets.Add(target);
        }

        return targets.ToArray();
    }


}