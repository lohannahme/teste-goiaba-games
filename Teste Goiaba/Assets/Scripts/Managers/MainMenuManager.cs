using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenuManager : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private GameObject _startButton;
    [SerializeField] private GameObject _quitButton;

    void Start()
    {
        AddListenersToButtons();
        SetInitialButtonSelected();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void AddListenersToButtons()
    {
        _quitButton.GetComponent<Button>().onClick.AddListener(QuitGame);
        _startButton.GetComponent<Button>().onClick.AddListener(StartGame);
    }

    private void SetInitialButtonSelected()
    {
        EventSystem.current.SetSelectedGameObject(_startButton);
    }


}
