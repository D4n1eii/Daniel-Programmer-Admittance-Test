using UnityEngine;


public enum SignalType
{
    Threat,
}

public struct SignalPopUpPayload : IPopUpRequestPayload
{
    public Vector2 Position { get; }
    public Transform FollowTarget { get; }
    public Vector3 Offset { get; }
    public SignalType SignalType { get; }


    public SignalPopUpPayload(Vector2 position,SignalType type, Transform followTarget = null,Vector3 offset = default)
    {
        Position = position;
        SignalType = type;
        FollowTarget = followTarget;
        Offset = offset;
    }
}
public class SignalPopUpManager 
{
    public static void RequestThreatPopup(Vector2 position,Transform followTarget = null,Vector3 offset = default)
    {
        GenericPoolableManager<SignalPopUpPayload>.RaisePoolRequest(new SignalPopUpPayload(position,SignalType.Threat,followTarget,offset));
    }
}
