using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private InteractUI _interactUI;
    [SerializeField] private PlayerInventoryUI _playerInventoryUI;

    public InteractUI interactUI => _interactUI;
    public PlayerInventoryUI playerInventoryUI => _playerInventoryUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
}
