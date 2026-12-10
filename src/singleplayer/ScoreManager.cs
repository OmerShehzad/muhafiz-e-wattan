using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour {

    public static int Score = 0;

    //   private Rigidbody rb;
    //   private int Score;

    //   Text text;
    //   //private object ScoreText;
    public Text ScoreText;
    public Text FullText;

    //   // Use this for initialization
    //   void Start () {

    //       rb = GetComponent<Rigidbody>();
    //       Score = 0;
    //       SetScoreText();
    //       FullText.text = "";
    //}

    //// Update is called once per frame
    //void Update () {
    //      // text.text = "Score" + Score;
    //}

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Equals("Quad"))
        {
            gameObject.GetComponent<BoxCollider>().enabled = false;//SetActive(false);
            Score = Score + 1;
            SetScoreText();
        }
    }

    void SetScoreText()
    {
        ScoreText.text = "Score: " + Score.ToString();
        if (Score >= 8)
        {
            FullText.text = "You r full: ";
        }
    }


    private void OnGUI()
    {
        GUI.Box(new Rect(90, 90, 90, 90),"Score: " + Score.ToString());
    }
}
