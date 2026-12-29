using UnityEngine;
using UnityEngine.Events;

public class AnimatorEventBridge : MonoBehaviour
{
    [SerializeField] private UnityEvent<string> _onNamedEvent;

    public void RaiseEvent(string eventName)
    {
        _onNamedEvent?.Invoke(eventName);
    }
}
    