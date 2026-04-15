using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button authorButton;
    [SerializeField] private Button exitButtonOption;
    [Header("Views")]
    [SerializeField] private GameObject authorsView;
    void Start()
    {
        playButton.onClick.AddListener(StartLevel1);
        authorButton.onClick.AddListener(OpenAuthorsView);
        exitButton.onClick.AddListener(ExitGame);
        exitButtonOption.onClick.AddListener(Menu);
    }

    private void StartLevel1()
    {
        SceneManager.LoadScene(1);
    }

    private void Menu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void OpenAuthorsView()
    {
        authorsView.SetActive(true);
    }
    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
