using PixelRPG.Gameplay.Movement;
using UnityEngine;

public class EntityDestructor : WorldObjectDestructor
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void CleanUp()
    {
        if (_isCleaningUp) return;

        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach(MonoBehaviour script in scripts)
        {
            if (script.GetComponent<SpriteRenderer>()) continue; 
            script.enabled = false;
        }
        base.CleanUp();
    }
}
