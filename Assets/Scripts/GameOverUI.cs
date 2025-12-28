using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] Button restartButton;
    [SerializeField] TMPro.TextMeshProUGUI resultText;

    private void Awake()
    {
        restartButton.onClick.AddListener(() =>
        {
            Hide();
            GameManager.Instance.NewGame();
        });
    }
    private void Start()
    {
        Hide();
        GameManager.Instance.OnVictory += GameManager_OnVictory;
        GameManager.Instance.OnExplode += GameManager_OnExplode;
    }

    private void GameManager_OnExplode(object sender, System.EventArgs e)
    {
        Show();
        resultText.text = "You Lose";
        resultText.color = Color.red;
    }

    private void GameManager_OnVictory(object sender, System.EventArgs e)
    {
        Show();
        resultText.text = "Victory";
        resultText.color = Color.green;
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
