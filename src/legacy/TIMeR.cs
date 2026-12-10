using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TIMeR : MonoBehaviour {
      float  TimeLift = 30.0f;
   


    // Use this for initialization
    void Start () {
      

    }

    // Update is called once per frame
    void Update () {

        TimeLift -= Time.deltaTime;
        if(TimeLift<0)
        {
            GameOver();
        }
           
        
	}

    private void GameOver()
    {
        throw new NotImplementedException();
    }
}
