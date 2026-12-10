using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class gamemanger3 : MonoBehaviour {
    public static GamePlayController instance { get; set; }
    public Image helth;
    public Text ammoText;
    public Text bullitsText;
    public Text gunName;
    public Image garnadeAndMagImage;
    public Sprite garnade, mag;
    public Text targetText;
    public Text timetext;
    int count = 0;


    public GameObject pauseMainPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject GameCompletPanel;


   // public int totalTargets_InLevel1 = 12;
//public int totalTargets_InLevel2 = 4;
    public int totalTargets_InLevel3 = 4;
    //public int totalTargets_InLevel4 = 4;
   // public int totalTargets_InLevel5 = 4;


    private void Awake()
    {
        //if (instance == null)
            //instance = this;
    }
    // Use this for initialization
    void Start()
    {
        Time.timeScale = 1;
        pauseMainPanel.SetActive(false);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        GameCompletPanel.SetActive(false);
        count = 0;
        targetText.text = count.ToString();
        AudioListener.volume = PlayerPrefs.GetFloat("volume");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!pauseMainPanel.activeInHierarchy)
            {
                pauseMainPanel.SetActive(true);
                pausePanel.SetActive(true);
                Time.timeScale = 0;
            }

        }
        SetHelth();

    }

    void SetHelth()
    {
        float health = FPSPlayer.instance.hitPoints;
        helth.fillAmount = health / 100f;
    }
    public void GunAmmo(int ammo, char name)
    {
        ammoText.text = ammo.ToString(); //WeaponBehavior.instance.ammo.ToString();
        if (name == 'g')
        {
            garnadeAndMagImage.sprite = garnade;
        }
        else
        {
            garnadeAndMagImage.sprite = mag;
        }
    }
    public void GunBulits(int bullit)
    {
        bullitsText.text = bullit.ToString();//WeaponBehavior.instance.bulletsLeft.ToString();
    }
    public void GunName(string name)
    {
        gunName.text = name;
    }
    public void CountTargets()
    {
        count++;
        targetText.text = count.ToString();
        if (PlayerPrefs.GetInt("LevelNum") == 1)
        {
           /* if (count == totalTargets_InLevel1)
            {
                Debug.Log("level complete");
                StartCoroutine(Wait());
            }*/

        }
        else if (PlayerPrefs.GetInt("LevelNum") == 2)
        {

           /* if (count == totalTargets_InLevel2)
            {
                Debug.Log("level complete");
                StartCoroutine(Wait());
            }*/
        }
        else if (PlayerPrefs.GetInt("LevelNum") == 3)
        {
            /*
            if (count == totalTargets_InLevel3)
            {
                Debug.Log("level complete");
                StartCoroutine(Wait());
            }*/
        }
        else if (PlayerPrefs.GetInt("LevelNum") == 4)
        {

           /* if (count == totalTargets_InLevel4)
            {
                Debug.Log("level complete");
                StartCoroutine(Wait());
            }*/
        }
        else if (PlayerPrefs.GetInt("LevelNum") == 5)
        {

            /*if (count == totalTargets_InLevel5)
            {
                Debug.Log("level complete");
                StartCoroutine(Wait());
            }*/
        }


    }
    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1);
        OnGameComplete();
    }
    public void OnGameComplete()
    {
        Time.timeScale = 0;
        pauseMainPanel.SetActive(true);
        GameCompletPanel.SetActive(true);
    }
    public void OnGameOver()
    {
        Time.timeScale = 0;
        pauseMainPanel.SetActive(true);
        gameOverPanel.SetActive(true);
    }
    public void OnResumeButtonClicked()
    {
        Time.timeScale = 1;
        pauseMainPanel.SetActive(false);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        GameCompletPanel.SetActive(false);
    }
    public void OnRestartButtonClicked()
    {
        SceneManager.LoadScene(PlayerPrefs.GetInt("LevelNum"));
    }
    public void OnNextlevelButtonClicked()
    {
        SceneManager.LoadScene(2);
    }
    public void OnNextlevel2ButtonClicked()
    {
        SceneManager.LoadScene(3);
    }
    public void OnNextlevel3ButtonClicked()
    {
        SceneManager.LoadScene(4);
    }
    public void OnNextlevel4ButtonClicked()
    {
        SceneManager.LoadScene(5);
    }

    public void OnMainMenuButtonClicked()
    {
        SceneManager.LoadScene(0);
    }
}
