using UnityEngine;

public class EffectAnimationListener : MonoBehaviour
{
    [SerializeField] private FlashEffect _flashEffect;

    public void HandleAnimationEvent(string eventName)
    {
        switch (eventName)
        {
            case "FlashWhite":
                _flashEffect.Flash(Color.white);
                break;

            case "FlashRed":
                _flashEffect.Flash(Color.red);
                break;
        }
    }
}
