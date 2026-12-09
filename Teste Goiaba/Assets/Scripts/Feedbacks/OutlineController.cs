using System.Collections;
using UnityEngine;

public class OutlineController : MonoBehaviour
{
    private float _fadeDuration = 0.5f;

    private Renderer _renderer;
    private MaterialPropertyBlock _propertyBlock;
    private Coroutine _fadeCoroutine;
    private ItemPickUp _itemPickup;

    private static readonly int AlphaID = Shader.PropertyToID("_Alpha");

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
        _renderer.GetPropertyBlock(_propertyBlock, 1);
        _propertyBlock.SetFloat(AlphaID, alpha);
        _renderer.SetPropertyBlock(_propertyBlock, 1);
    }

    private IEnumerator FadeOutline(float target)
    {
        _renderer.GetPropertyBlock(_propertyBlock, 1);

        float start = _propertyBlock.GetFloat(AlphaID);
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
        _renderer = GetComponent<Renderer>();
        _propertyBlock = new MaterialPropertyBlock();
        _itemPickup = GetComponent<ItemPickUp>();
    }

    private void SubscribeEvents()
    {
        _itemPickup.PlayerEnterCollectRange += StartFade;
    }

    private void UnsubscribeEvents()
    {
        _itemPickup.PlayerEnterCollectRange -= StartFade;
    }
}
