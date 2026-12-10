using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour {
    public GameObject gameName;
    public GameObject mainMenu;
    public GameObject modeSelection;
    public GameObject levelSelection;
    public GameObject settingMenu;
    public GameObject helpMenu;
    public GameObject quitMenu;
    public Slider slider;
    public AudioSource soundSource;
    public AudioClip clickSound, hoverSound;
    // Use this for initialization
    void Start() {
        slider.value = PlayerPrefs.GetFloat("volume");
        OnSliderBarValueChange();
        mainMenu.SetActive(true);
        gameName.SetActive(true);
        modeSelection.SetActive(false);
        levelSelection.SetActive(false);
        settingMenu.SetActive(false);
        helpMenu.SetActive(false);
        quitMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update() {

    }
    public void OnClickSound()
    {
        soundSource.PlayOneShot(clickSound);
    }
    public void OnHoverSound()
    {
        soundSource.PlayOneShot(hoverSound);
    }

    //MainMenu   , Level menu  and Mode Selection
    public void OnGamePlayButton()
    {
        OnClickSound();
        modeSelection.SetActive(true);
        mainMenu.SetActive(false);
    }
    public void OnSinglePlayerButtonClicked()
    {
        OnClickSound();
        levelSelection.SetActive(true);
        modeSelection.SetActive(false);
        gameName.SetActive(false);
    }
    public void OnLevelButtonClicked(int index)
    {
        OnClickSound();
        PlayerPrefs.SetInt("LevelNum", index);
        SceneManager.LoadScene(index);
        
    }
    public void OnSettingButtonClicked()
    {
        OnClickSound();
        settingMenu.SetActive(true);
        mainMenu.SetActive(false);
       // gameName.SetActive(false);
    }
    public void OnHelpButtonClicked()
    {
        OnClickSound();
        helpMenu.SetActive(true);
        mainMenu.SetActive(false);
        gameName.SetActive(false);
    }
    public void OnQuitButtonClicked()
    {
        OnClickSound();
        quitMenu.SetActive(true);
        mainMenu.SetActive(false);
        gameName.SetActive(false);
    }
    //Level Selection
    public void OnLevelBackButtonClicked()
    {
        OnClickSound();
        modeSelection.SetActive(true);
        levelSelection.SetActive(false);
        gameName.SetActive(true);
    }
    //ModeSelction 
    public void OnModeBackButtonClicked()
    {
        OnClickSound();
        mainMenu.SetActive(true);
        gameName.SetActive(true);
        modeSelection.SetActive(false);
    }

    //Setting Menu Buttons Methods
    public void OnSliderBarValueChange()
    {
        AudioListener.volume = slider.value;
        PlayerPrefs.SetFloat("volume", slider.value);
    }
    public void OnOkButtonClicked()
    {
        OnClickSound();
        mainMenu.SetActive(true);
        gameName.SetActive(true);
        settingMenu.SetActive(false);
    }
    //Help menu
    public void OnHelpBackButtonClicked()
    {
        OnClickSound();
        mainMenu.SetActive(true);
        gameName.SetActive(true);
        helpMenu.SetActive(false);
    }
    // Quit Action Menu
    public void OnYesButtonClicked()
    {
        OnClickSound();
        Application.Quit();
    }
    public void OnNoButtonClicked()
    {
        OnClickSound();
        mainMenu.SetActive(true);
        gameName.SetActive(true);
        quitMenu.SetActive(false);
    }
}
