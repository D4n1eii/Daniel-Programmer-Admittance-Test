using UnityEngine;
using System;

public static class PopUpManager
{
    public static event Action<PopUpType, float, Vector2> OnPopUpRequested;

    public static void RequestPopUp(PopUpType type, float amount, Vector2 position)
    {
        OnPopUpRequested?.Invoke(type, amount, position);
    }
}