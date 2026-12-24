using System;
using System.Collections;
using TMPro;
using UnityEngine;

public enum PopUpType
{
    Damage,
    Healing,
    Work,
}
public class TextPopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textMeshProGUI;

    public event Action<TextPopUp> OnAnimationFinished;

    public void Setup(PopUpType type, string text, Vector2 position)
    {
        transform.position = position;

        switch (type)
        {
            case PopUpType.Damage:
                _textMeshProGUI.color = Color.red;
                break;

            case PopUpType.Healing:
                _textMeshProGUI.color = Color.green;
                break;

            case PopUpType.Work:
                _textMeshProGUI.color = Color.yellow;
                break;
        }

        _textMeshProGUI.text = text;

        StartCoroutine(Animate());
    }
    public IEnumerator Animate()
    {
        float duration = 1f;
        float elapsed = 0f;

        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + Vector3.up;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.position = Vector3.Lerp(startPosition, endPosition, t);

            yield return null;
        }
        OnAnimationFinished?.Invoke(this);
    }
}