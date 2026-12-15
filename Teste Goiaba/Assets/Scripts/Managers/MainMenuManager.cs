using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;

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
        float timeToWait = TransitionUI.Instance.FadeInTransition();

        StartCoroutine(WaitToLoadScene(timeToWait));
    }

    private IEnumerator WaitToLoadScene(float Time)
    {
        yield return new WaitForSeconds(Time);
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
