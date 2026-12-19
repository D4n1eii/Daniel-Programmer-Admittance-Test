using System.Collections;
using UnityEngine;

public abstract class SpriteEffect : MonoBehaviour
{
    [SerializeField] protected SpriteRenderer _targetRenderer;

    protected Shader ShaderGUIText { get; private set; }
    protected Shader ShaderSpritesDefault { get; private set; }
    protected Timer _timer;

    protected virtual void Awake()
    {
        if (_targetRenderer == null)
        {
            _targetRenderer = GetComponentInParent<SpriteRenderer>();
        }

        ShaderGUIText = Shader.Find("GUI/Text Shader");
        ShaderSpritesDefault = Shader.Find("Sprites/Default");
    }


    public virtual void Trigger() { }
}