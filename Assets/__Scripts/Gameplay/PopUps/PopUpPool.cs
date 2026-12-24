using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class PopUpPool : MonoBehaviour
{

    private ObjectPool<TextPopUp> _popUpPool;

    [SerializeField] private TextPopUp _popUpPrefab;

    private void Awake()
    {
        _popUpPool = new ObjectPool<TextPopUp>(
            createFunc: CreatePopUp,
            actionOnGet: popup => popup.gameObject.SetActive(true),
            actionOnRelease: popup => popup.gameObject.SetActive(false),
            actionOnDestroy: popup => Destroy(popup.gameObject)
        );
    }

    private void OnEnable()
    {
        PopUpManager.OnPopUpRequested += HandlePopUpRequest;
    }

    private void OnDisable()
    {
        PopUpManager.OnPopUpRequested -= HandlePopUpRequest;
    }

    private void HandlePopUpRequest(PopUpType type, float amount, Vector2 position)
    {
        TextPopUp popUp = _popUpPool.Get();
        popUp.Setup(type, amount.ToString(),position);
    }

    private TextPopUp CreatePopUp()
    {

        TextPopUp popup = Instantiate(_popUpPrefab,transform.position,Quaternion.identity,transform);
        popup.gameObject.SetActive(false);
        popup.OnAnimationFinished += HandleAnimationFinished;
        return popup;
    }

    private void HandleAnimationFinished(TextPopUp popup)
    {
        _popUpPool.Release(popup);

    }
}