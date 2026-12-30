using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour
{

    [SerializeField]
    private Button[] levelButtons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateLevelsUI();
    }

    void UpdateLevelsUI()
    {
        for(int i = 0; i < levelButtons.Length; i++) 
        {
            levelButtons[i].interactable = false;
        }

        int unlockedLevels = PlayerPrefs.GetInt("UnlockedLevels", 1);

        for(int i = 0; i < unlockedLevels; i++)
        {
            levelButtons[i].interactable = true;
            levelButtons[i].transform.Find("Lock").gameObject.SetActive(false);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenLevel(int levelNum)
    {
        SceneManager.LoadScene("Level" + levelNum);
    }

}
