using System;

public static class GenericPoolableManager<TPayload> where TPayload : struct, IPayload
{
    public static event Action<TPayload> OnPoolRequested;

    public static void RaisePoolRequest(TPayload payload)
    {
        OnPoolRequested?.Invoke(payload);
    }
}

