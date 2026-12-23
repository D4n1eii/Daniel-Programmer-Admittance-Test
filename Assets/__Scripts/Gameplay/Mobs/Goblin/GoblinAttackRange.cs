using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Player;
using System;
using UnityEngine;

public class GoblinAttackRange : RangeContainer
{
    public event Action<Player> PlayerEntered;
    public event Action<Player> PlayerExited;

    protected override void Start()
    {
        base.Start();
        _collider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.transform.root.GetComponent<Player>();

        if (player == null) return;

        Collider2D collisionCollider = player.GetComponent<Collider2D>();

        if (other != collisionCollider) return;

        PlayerEntered?.Invoke(player);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Player player = other.transform.root.GetComponent<Player>();

        if (player == null) return;

        Collider2D collisionCollider = player.GetComponent<Collider2D>();

        if (other != collisionCollider) return;

        PlayerExited?.Invoke(player);
    }
}
