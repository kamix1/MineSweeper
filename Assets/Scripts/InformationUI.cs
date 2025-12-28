using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InformationUI : MonoBehaviour
{
    public static InformationUI Instance { get; private set; }
    [SerializeField] private Button resetButton;
    [SerializeField] private Button backToMainMenuButton;
    [SerializeField] private TextMeshProUGUI mineText;
    [SerializeField] private TextMeshProUGUI timeText;
    private int minutes;
    private int seconds;
    private float temp;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        backToMainMenuButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(0);
        });
        resetButton.onClick.AddListener(() =>
        {
            GameManager.Instance.NewGame();
        });
        GameManager.Instance.OnFlagged += GameManager_OnFlagged;
        GameManager.Instance.OnUnflagged += GameManager_OnUnflagged;
        if (OptionsMenuUI.Instance.width != 0)
        {
            mineText.text = OptionsMenuUI.Instance.bombs.ToString();
        }
        else
        {
            mineText.text = "70";
        }
    }

    public void Reset()
    {
        if (OptionsMenuUI.Instance.width != 0)
        {
            mineText.text = OptionsMenuUI.Instance.bombs.ToString();
        }
        else
        {
            mineText.text = "70";
        }
        minutes = 0;
        seconds = 0;
        temp = 0;
    }
    private void GameManager_OnUnflagged(object sender, System.EventArgs e)
    {
        Debug.Log("UnFlag");
        int curentMinesCount = int.Parse(mineText.text);
        curentMinesCount++;
        mineText.text = curentMinesCount.ToString();
    }

    private void GameManager_OnFlagged(object sender, System.EventArgs e)
    {
        Debug.Log("Flag");
        int curentMinesCount = int.Parse(mineText.text);
        curentMinesCount--;
        mineText.text = curentMinesCount.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.Instance.IsGameover())
        temp += Time.deltaTime;
        seconds = (int)temp;
        if(seconds == 60)
        {
            minutes++;
            temp = 0;
        }
        timeText.text = $"{minutes:D2}:{seconds:D2}";
    }

}
