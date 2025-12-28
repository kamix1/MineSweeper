using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.SceneManagement.SceneManager;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button startGameButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button optionsButton;
    private void Start()
    {
        startGameButton.onClick.AddListener(() =>
        {
            LoadScene(1);
        });
        optionsButton.onClick.AddListener(() =>
        {
            OptionsMenuUI.Instance.Show();
        });
        exitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });

    }
}
