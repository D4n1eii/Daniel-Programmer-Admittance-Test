using UnityEngine;
using UnityEngine.Pool;

public abstract class GenericObjectPool<TPopUp, TPayload> : MonoBehaviour
    where TPopUp : Component
    where TPayload : IPopUpRequestPayload
{
    protected ObjectPool<TPopUp> _popUpPool;

    [SerializeField] protected TPopUp _popUpPrefab;

    protected int _popupIndex = 0;

    protected virtual void Awake()
    {
        _popUpPool = new ObjectPool<TPopUp>(
            createFunc: CreatePopUp,
            actionOnGet: OnPopUpGet,
            actionOnRelease: OnPopUpRelease,
            actionOnDestroy: OnPopUpDestroy
        );
    }

    protected abstract void OnEnable();

    protected abstract void OnDisable();

    protected virtual void OnDestroy()
    {
        _popUpPool?.Dispose();
    }

    protected virtual void HandlePopUpRequest(TPayload payload)
    {
        if (_popUpPool == null) return;

        TPopUp popUp = _popUpPool.Get();
        popUp.transform.position = payload.Position;
        ConfigurePopUp(popUp, payload);
    }

    protected abstract void ConfigurePopUp(TPopUp popUp, TPayload payload);

    protected virtual TPopUp CreatePopUp()
    {
        TPopUp popup = Instantiate(_popUpPrefab, transform.position, Quaternion.identity, transform);
        popup.gameObject.SetActive(false);
        return popup;
    }

    protected virtual void OnPopUpGet(TPopUp popup)
    {
        popup.gameObject.SetActive(true);
    }

    protected virtual void OnPopUpRelease(TPopUp popup)
    {
        if (popup == null) return;
        popup.gameObject.SetActive(false);
    }

    protected virtual void OnPopUpDestroy(TPopUp popup)
    {
        if (popup == null) return;
        Destroy(popup.gameObject);
    }


}
