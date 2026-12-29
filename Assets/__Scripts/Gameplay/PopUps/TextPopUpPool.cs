using UnityEngine;

public class TextPopUpPool : GenericObjectPool<TextPopUp,TextPopUpPayload>
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        GenericPopUpManager<TextPopUpPayload>.OnPopUpRequested += HandlePopUpRequest;
    }

    protected override void OnDisable()
    {
        GenericPopUpManager<TextPopUpPayload>.OnPopUpRequested -= HandlePopUpRequest;

    }

    protected override void ConfigurePopUp(TextPopUp popUp, TextPopUpPayload payload)
    {
        popUp.AnimationFinished -= HandleAnimationFinished;
        popUp.AnimationFinished += HandleAnimationFinished;

        popUp.SetUp(payload.TextNumber, payload.TextType);
    }


    protected override void HandlePopUpRequest(TextPopUpPayload payload)
    {
        base.HandlePopUpRequest(payload);
    }

    protected void HandleAnimationFinished(TextPopUp popup)
    {
        _popUpPool.Release(popup);
    }


}