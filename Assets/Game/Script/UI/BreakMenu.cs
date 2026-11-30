using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class BreakMenu : MonoBehaviour
{
    //[SerializeField] private GameObject _optionsPanel;
    [SerializeField] private GameObject _pausePanel;

    public bool _isPaused { get; private set; }


    public void TogglePause()
    {
        SetPaused(!_isPaused);
    }

    public void ResumeButton()
    {
        SetPaused(!_pausePanel.activeSelf);
    }

    //public void SettingsButton()
    //{
    //    if (_optionsPanel == null)
    //    {
    //        return;
    //    }

    //    _optionsPanel.SetActive(!_optionsPanel.activeSelf);

    //    if (_pausePanel != null)
    //    {
    //        _pausePanel.SetActive(!_optionsPanel.activeSelf);
    //    }
    //}

    public void MenuButton()
    {
        _isPaused = false;
        SceneManager.LoadScene("Menu Scene");
    }

    public void SetPaused(bool paused)
    {
        _isPaused = paused;

        if (_pausePanel != null)
        {
            _pausePanel.SetActive(paused);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else 
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        //if (!paused && _optionsPanel != null)
        //{
        //    _optionsPanel.SetActive(false);
        //}

        Time.timeScale = paused ? 0f : 1f;
    }

    void OnDestroy()
    {
        if (_isPaused)
        {
            Time.timeScale = 1f;
        }
    }
}
