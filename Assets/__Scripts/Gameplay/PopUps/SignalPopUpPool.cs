using System.Collections.Generic;
using UnityEngine;



public class SignalPopUpPool : GenericObjectPool<SignalPopup, SignalPopUpPayload>
{
    private readonly HashSet<Transform> _activeTargets = new();
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        GenericPoolableManager<SignalPopUpPayload>.OnPoolRequested += HandlePoolRequest;
    }

    protected override void OnDisable()
    {
        GenericPoolableManager<SignalPopUpPayload>.OnPoolRequested -= HandlePoolRequest;
    }

    protected SignalPopup CreatePopup(SignalPopup prefab, Transform container)
    {
        SignalPopup popup = Instantiate(prefab, container);
        popup.gameObject.SetActive(false);
        return popup;
    }

    protected override void HandlePoolRequest(SignalPopUpPayload payload)
    {

        if (payload.FollowTarget != null && _activeTargets.Contains(payload.FollowTarget))
            return;

        if (payload.FollowTarget != null) _activeTargets.Add(payload.FollowTarget);


        SignalPopup popup = _pool.Get();

        popup.AnimationFinished -= HandleAnimationFinished;
        popup.AnimationFinished += HandleAnimationFinished;

        popup.transform.position = payload.Position;
        ConfigurePoolable(popup, payload);
    }


    protected override void ConfigurePoolable(SignalPopup popUp, SignalPopUpPayload payload)
    {
        popUp.AnimationFinished -= HandleAnimationFinished;
        popUp.AnimationFinished += HandleAnimationFinished;

        popUp.SetUp(payload.FollowTarget, payload.Offset);
    }
    private void HandleAnimationFinished(SignalPopup popup)
    {
        Transform target = popup.FollowTarget;
        if (target != null)
        {
            _activeTargets.Remove(target);
        }
        _pool.Release(popup);  
    }

    protected void OnPopupGet(SignalPopup popup)
    {
        popup.gameObject.SetActive(true);
    }

    protected void OnPopupRelease(SignalPopup popup)
    {
        if (popup == null) return;
        popup.gameObject.SetActive(false);
    }

    protected void OnPopupDestroy(SignalPopup popup)
    {
        if (popup == null) return;
        Destroy(popup.gameObject);
    }

    protected override void OnDestroy()
    {
        _pool.Dispose();
    }


}
