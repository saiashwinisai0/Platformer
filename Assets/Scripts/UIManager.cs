using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{

    public TMP_Text coinText;
    int coinCount = 0;
    public GameObject resultPanel;
    public static UIManager instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateCoinText()
    {
        coinCount++;
        coinText.text = "Coins: " + coinCount.ToString();
    }

    public void ShowResultPanel()
    {
        resultPanel.SetActive(true);
        PlayerPrefs.SetInt("UnlockedLevels", PlayerPrefs.GetInt("UnlockedLevels") + 1);
    }

    public void GotoMenu()

    {
        SceneManager.LoadScene("MenuScene");
    }

}
