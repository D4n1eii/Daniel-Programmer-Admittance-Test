using UnityEngine;



public enum TextType
{
    Damage,
    Gold,
    Rock,
    Wood,
    Hammer,
    Axe,
    Healing,
}

public struct TextPopUpPayload : IPopUpRequestPayload
{
    public Vector2 Position {get;}

    public float TextNumber { get; }

    public TextType TextType { get; }


    public TextPopUpPayload(Vector2 position,float text, TextType type)
    {
        Position = position;
        TextNumber = text;
        TextType = type;
    }
}

public static class TextPopUpManager
{
    public static void RequestDamagePopUp(Vector2 position, float amount)
    {
        GenericPopUpManager<TextPopUpPayload>.RaisePopUpRequested(new TextPopUpPayload(position, amount, TextType.Damage));
    }

    public static void RequestGoldMinePopUp(Vector2 position, float amount)
    {
        GenericPopUpManager<TextPopUpPayload>.RaisePopUpRequested(new TextPopUpPayload(position, amount, TextType.Gold));
    }

    public static void RequestRockMinePopUp(Vector2 position, float amount)
    {
        GenericPopUpManager<TextPopUpPayload>.RaisePopUpRequested(new TextPopUpPayload(position, amount, TextType.Rock));
    }

    public static void RequestHammerPopUp(Vector2 position, float amount)
    {
        GenericPopUpManager<TextPopUpPayload>.RaisePopUpRequested(new TextPopUpPayload(position, amount, TextType.Hammer));
    }

    public static void RequestAxePopUp(Vector2 position, float amount)
    {
        GenericPopUpManager<TextPopUpPayload>.RaisePopUpRequested(new TextPopUpPayload(position, amount, TextType.Axe));
    }
}