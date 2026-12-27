using System.Collections;
using UnityEngine;

public abstract class SpriteEffect : MonoBehaviour , INonDirectionalEffect
{
    [SerializeField] protected SpriteRenderer _targetRenderer;

    protected Shader ShaderGUIText { get; private set; }
    protected Shader ShaderSpritesDefault { get; private set; }
    protected Timer _timer;


    public void SetTarget(SpriteRenderer target)
    {
        _targetRenderer = target;
    }
    protected virtual void Awake()
    {
        ShaderGUIText = Shader.Find("GUI/Text Shader");
        ShaderSpritesDefault = Shader.Find("Sprites/Default");
    }


    public abstract void Trigger();
}