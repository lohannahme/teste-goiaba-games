using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private float _maxAnimationFrameRate;
    [SerializeField] private float _minAnimationFrameRate;

    private readonly int _walkSpeedHash = Animator.StringToHash("SpeedMultiplier");

    void Start()
    {
        GetComponents();
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    public void SetDirection(Vector2 direction)
    {
        if (direction.x > 0)
        {
            _spriteRenderer.flipX = true;
        }
        else if (direction.x < 0)
        {
            _spriteRenderer.flipX = false;
        }

        if(direction != Vector2.zero)
        {
            _animator.SetBool("isWalking", true);
        }
        else
        {
            _animator.SetBool("isWalking", false);
        }
 
        UpdateWalkingAnimationFrameRate(direction);
    }

    private void UpdateWalkingAnimationFrameRate(Vector2 direction)
    {
        float intensity = Mathf.Max(Mathf.Abs(direction.x),Mathf.Abs(direction.y));

        _animator.SetFloat(_walkSpeedHash, intensity);
    }


    private void GetComponents()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void SubscribeEvents()
    {
        PlayerMovement.OnMovePlayer += SetDirection;
    }

    private void UnsubscribeEvents()
    {
        PlayerMovement.OnMovePlayer -= SetDirection;
    }
}
