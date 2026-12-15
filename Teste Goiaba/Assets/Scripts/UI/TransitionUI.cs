using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionUI : MonoBehaviour
{
    [SerializeField] private float _fadeTime;
    [SerializeField] private float _timeToWait = 1;

    private CanvasGroup _canvasGroup;

    public static TransitionUI Instance { get; private set; }

    private void Awake()
    {
        GetComponents();
        MakeSingleton();
    }

    void Start()
    {
        
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }


    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FadeOutTransition();
    }


    public float FadeInTransition()
    {
        _canvasGroup.DOKill();
        _canvasGroup.DOFade(1, _fadeTime);
        return _fadeTime + _timeToWait;
    }

    public float FadeOutTransition()
    {
        _canvasGroup.DOKill();
        _canvasGroup.DOFade(0, _fadeTime);
        return _fadeTime + _timeToWait;
    }

    private void GetComponents()
    {
        _canvasGroup = GetComponentInChildren<CanvasGroup>(); 
    }

    private void MakeSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void SubscribeEvents()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void UnsubscribeEvents()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

}
