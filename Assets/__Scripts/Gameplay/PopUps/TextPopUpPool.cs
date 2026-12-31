using UnityEngine;

public class TextPopUpPool : GenericObjectPool<TextPopUp,TextPopUpPayload>
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        GenericPoolableManager<TextPopUpPayload>.OnPoolRequested += HandlePoolRequest;
    }

    protected override void OnDisable()
    {
        GenericPoolableManager<TextPopUpPayload>.OnPoolRequested -= HandlePoolRequest;

    }

    protected override void ConfigurePoolable(TextPopUp popUp, TextPopUpPayload payload)
    {
        popUp.AnimationFinished -= HandleAnimationFinished;
        popUp.AnimationFinished += HandleAnimationFinished;

        popUp.SetUp(payload.TextNumber, payload.TextType);
    }


    protected override void HandlePoolRequest(TextPopUpPayload payload)
    {
        base.HandlePoolRequest(payload);
    }

    protected void HandleAnimationFinished(TextPopUp popup)
    {
        _pool.Release(popup);
    }


}