using System.Collections;
using UnityEngine;

public class NPCOutlineController : MonoBehaviour
{
    private float _fadeDuration = 0.5f;

    private SpriteRenderer _spriteRenderer;
    private MaterialPropertyBlock _propertyBlock;
    private Coroutine _fadeCoroutine;
    private NPCInteraction _npcInteraction;

    private static readonly int _AlphaID = Shader.PropertyToID("_OutlineAlpha");

    void Awake()
    {
        GetComponents();
        SetAlpha(0f);
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void SetAlpha(float alpha)
    {
        _spriteRenderer.GetPropertyBlock(_propertyBlock, 0);
        _propertyBlock.SetFloat(_AlphaID, alpha);
        _spriteRenderer.SetPropertyBlock(_propertyBlock, 0);
    }

    private IEnumerator FadeOutline(float target)
    {
        _spriteRenderer.GetPropertyBlock(_propertyBlock, 0);

        float start = _propertyBlock.GetFloat(_AlphaID);
        float elapsed = 0f;

        while (elapsed < _fadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / _fadeDuration);

            SetAlpha(Mathf.Lerp(start, target, t));

            yield return null;
        }

        SetAlpha(target);
    }

    private void StartFade(bool Bool)
    {
        if (_fadeCoroutine != null)
            StopCoroutine(_fadeCoroutine);

        if (Bool)
        {
            _fadeCoroutine = StartCoroutine(FadeOutline(1f));
        }
        else
        {
            _fadeCoroutine = StartCoroutine(FadeOutline(0f));
        }
    }

    private void GetComponents()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _propertyBlock = new MaterialPropertyBlock();
        _npcInteraction = GetComponent<NPCInteraction>();
    }

    private void SubscribeEvents()
    {
        _npcInteraction.PlayerEnterInteractionRadius += StartFade;
    }

    private void UnsubscribeEvents()
    {
        _npcInteraction.PlayerEnterInteractionRadius -= StartFade;
    }
}
