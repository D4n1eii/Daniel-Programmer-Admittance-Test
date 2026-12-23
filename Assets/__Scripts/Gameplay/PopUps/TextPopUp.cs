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
    public void Setup(string text,PopUpType type)
    {
        switch (type)
        {
            case (PopUpType.Damage):
                _textMeshProGUI.color = Color.red;
                break;

            case (PopUpType.Healing):
                _textMeshProGUI.color = Color.green;
                break;
        }

        _textMeshProGUI.text = text;
    }
}
