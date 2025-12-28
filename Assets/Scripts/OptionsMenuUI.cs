using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class OptionsMenuUI : MonoBehaviour
{
    public static OptionsMenuUI Instance { get; private set; }
    [SerializeField] private Button saveButton;
    [SerializeField] private TMP_InputField heightInputField;
    [SerializeField] private TMP_InputField widthInputField;
    [SerializeField] private TMP_InputField bombCountInputField;
    public int height;
    public int width;
    public int bombs;
    private void Awake()
    {
        Instance = this;
        saveButton.onClick.AddListener(() =>
        {
            int.TryParse(heightInputField.text, out int height);
            this.height = height;
            int.TryParse(widthInputField.text, out int width);
            this.width = width;
            int.TryParse(bombCountInputField.text, out int bombCount);
            bombs = bombCount;
            Hide();
        });
    }

    private void Start()
    {
        Hide();
    }
    public void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide() 
    {
        gameObject.SetActive(false);
    }
}
