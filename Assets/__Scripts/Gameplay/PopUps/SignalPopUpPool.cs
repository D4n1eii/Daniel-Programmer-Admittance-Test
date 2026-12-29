using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Pool;


[Serializable]
public class SignalPoolConfig
{
    public SignalType SignalType;
    public SignalPopup Prefab;
    public Transform Container;
}
public class SignalPopUpPool : MonoBehaviour
{
    [SerializeField] private SignalPoolConfig[] _configs;

    private Dictionary<SignalType, ObjectPool<SignalPopup>> _poolsByType = new();
    private Dictionary<SignalPopup, ObjectPool<SignalPopup>> _poolByPopup = new();

    private void Awake()
    {
        foreach (SignalPoolConfig config in _configs)
        {
            SignalPopup prefab = config.Prefab;
            Transform container = config.Container;

            ObjectPool<SignalPopup> pool = null;

            pool = new ObjectPool<SignalPopup>(
                createFunc: () =>
                {
                    SignalPopup popup = CreatePopup(prefab, container);
                    _poolByPopup.Add(popup, pool);
                    return popup;
                },
                actionOnGet: OnPopupGet,
                actionOnRelease: OnPopupRelease,
                actionOnDestroy: OnPopupDestroy
            );

            _poolsByType.Add(config.SignalType, pool);
        }
    }

    private void OnEnable()
    {
        GenericPopUpManager<SignalPopUpPayload>.OnPopUpRequested += HandlePopUpRequest;
    }

    private void OnDisable()
    {
        GenericPopUpManager<SignalPopUpPayload>.OnPopUpRequested -= HandlePopUpRequest;
    }

    private SignalPopup CreatePopup(SignalPopup prefab, Transform container)
    {
        SignalPopup popup = Instantiate(prefab, container);
        popup.gameObject.SetActive(false);
        return popup;
    }

    private void HandlePopUpRequest(SignalPopUpPayload payload)
{
    if (!_poolsByType.TryGetValue(payload.SignalType, out var pool))
        return;

    SignalPopup popup = pool.Get();

    popup.AnimationFinished -= HandleAnimationFinished;
    popup.AnimationFinished += HandleAnimationFinished;

    popup.transform.position = payload.Position;

    popup.SetUp(payload.FollowTarget, payload.Offset);
}
    private void HandleAnimationFinished(SignalPopup popup)
    {
        if (_poolByPopup.TryGetValue(popup, out ObjectPool<SignalPopup> pool))
        {
            pool.Release(popup);
        }
    }

    private void OnPopupGet(SignalPopup popup)
    {
        popup.gameObject.SetActive(true);
    }

    private void OnPopupRelease(SignalPopup popup)
    {
        if (popup == null) return;
        popup.gameObject.SetActive(false);
    }

    private void OnPopupDestroy(SignalPopup popup)
    {
        if (popup == null) return;
        Destroy(popup.gameObject);
    }

    public void OnDestroy()
    {
        foreach (var pool in _poolsByType.Values)
            pool.Dispose();
    }


}
