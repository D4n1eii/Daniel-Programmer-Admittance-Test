using PixelRPG.Gameplay.Player;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDestructor : EntityDestructor
{
    [SerializeField] private Player _player;
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void CleanUp()
    {
        _player.GetComponent<PlayerInput>().enabled = false;

        base.CleanUp();
    }
}
