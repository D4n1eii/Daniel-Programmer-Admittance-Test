using System.Collections.Generic;
using UnityEngine;

public class ProjectilePool : GenericObjectPool<Projectile,ProjectilePayload>
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        GenericPoolableManager<ProjectilePayload>.OnPoolRequested += HandlePoolRequest;
    }

    protected override void OnDisable()
    {
        GenericPoolableManager<ProjectilePayload>.OnPoolRequested -= HandlePoolRequest;
    }

    protected Projectile CreateProjectile(Projectile prefab, Transform container)
    {
        Projectile projectile = Instantiate(prefab, container);
        projectile.gameObject.SetActive(false);
        return projectile;
    }

    protected override void HandlePoolRequest(ProjectilePayload payload)
    {
        Projectile projectile = _pool.Get();

        projectile.AnimationFinished -= HandleAnimationFinished;
        projectile.AnimationFinished += HandleAnimationFinished;

        projectile.transform.position = payload.Position;
        ConfigurePoolable(projectile, payload);
    }


    protected override void ConfigurePoolable(Projectile Projectile, ProjectilePayload payload)
    {
        Projectile.AnimationFinished -= HandleAnimationFinished;
        Projectile.AnimationFinished += HandleAnimationFinished;

        Projectile.SetUp(payload.FollowTarget,payload.ProjectileType);
    }
    private void HandleAnimationFinished(Projectile projectile)
    {
        Transform target = projectile.FollowTarget;
      
        _pool.Release(projectile);
    }

    protected void OnPopupGet(Projectile projectile)
    {
        projectile.gameObject.SetActive(true);
    }

    protected void OnPopupRelease(Projectile projectile)
    {
        if (projectile == null) return;
        projectile.gameObject.SetActive(false);
    }

    protected void OnPopupDestroy(Projectile projectile)
    {
        if (projectile == null) return;
        Destroy(projectile.gameObject);
    }

    protected override void OnDestroy()
    {
        _pool.Dispose();
    }
}
