using UnityEngine;


public enum ProjectileType
{
    Arrow,
}

public struct ProjectilePayload : IPayload
{
    public Vector2 Position { get; }
    public Transform FollowTarget { get; }
    public ProjectileType ProjectileType { get; }

    public ProjectilePayload(Vector2 position,ProjectileType type, Transform followTarget)
    {
        Position = position;
        ProjectileType = type;
        FollowTarget = followTarget;
    }
}

public class ProjectileManager
{
    public static void RequestArrow(Vector2 position, Transform followTarget)
    {
        GenericPoolableManager<ProjectilePayload>.RaisePoolRequest(new ProjectilePayload(position, ProjectileType.Arrow, followTarget));
    }
}
