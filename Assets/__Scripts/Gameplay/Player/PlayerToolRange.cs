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

        Debug.Log($"Detected colliders: {colliders.Length}");

        List<T> targets = new List<T>();

        foreach (Collider2D collider in colliders)
        {
            Debug.Log($"Detected: {collider.name} | Layer: {LayerMask.LayerToName(collider.gameObject.layer)}");

            T target = collider.GetComponent<T>();

            if (target != null)
                targets.Add(target);
        }

        return targets.ToArray();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = UnityEngine.Color.green;
        Gizmos.DrawWireSphere(transform.position, Size);
    }
}