using System;

public static class GenericPopUpManager<T> where T : struct, IPopUpRequestPayload
{
    public static event Action<T> OnPopUpRequested;

    public static void RaisePopUpRequested(T payload)
    {
        OnPopUpRequested?.Invoke(payload);
    }
}

