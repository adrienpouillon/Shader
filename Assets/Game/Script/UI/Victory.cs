using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Victory : MonoBehaviour
{
    [SerializeField] GameObject _victoryPanel;
    [SerializeField] GameObject _UIPanel;

    bool _victory;  
    public bool victory => _victory;
    void Start()
    {
        _victory = false;
        _victoryPanel.SetActive(!_victoryPanel.activeSelf);
    }
    public void MenuButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu Scene");
    }
    public void SetVictory()
    {
        if(victory)
        {
            _victoryPanel.SetActive(_victoryPanel.activeSelf);
        }
    }
    void Update()
    {
        
    }
}
