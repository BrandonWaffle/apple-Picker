using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Basket : MonoBehaviour{
public  ScoreCounter scoreCounter;
    
    void Start()
    {
        // find a gameobject named scorecounter in the scene hierachy
        GameObject scoreGO = GameObject.Find("ScoreCounter");
        // Get the ScoreCounter (script) compent of scoreGO
        scoreCounter = scoreGO.GetComponent<ScoreCounter>();
    }

    
    void Update()
    {

        // get the current screen position of the mouse from the input
        Vector3 mousePos2D = Input.mousePosition;

        // The Camera's z postion sets how far to push the mouse into 3D
        // If this line causes a NullReferenceException, select the Main Camera
        // in the Heirarchy and set its tag to MainCamera in the Inspector.
        mousePos2D.z = -Camera.main.transform.position.z;

        // convert the point from 2D screen space into 3D game world space
        Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);

        // move the x position of this Basket to the X position of the mouse
        Vector3 pos = this.transform.position;
        pos.x = mousePos3D.x;
        this.transform.position = pos;

    }

    void OnCollisionEnter(Collision coll){
        // Find out what hit this basket
        GameObject collidedWith = coll.gameObject;

        if(collidedWith.CompareTag("Apple")){
            Destroy(collidedWith);
            // Increase the score
            scoreCounter.score += 100;
            HighScore.TRY_SET_HIGH_SCORE(scoreCounter.score);
            
            // How to advance to each round
            if (GameManager.Instance) GameManager.Instance.OnScoreChanged(scoreCounter.score);
        }
        else if (collidedWith.CompareTag("Branch"))
        {
            Destroy(collidedWith);


            // branch = istant game over
            if (GameManager.Instance) GameManager.Instance.GameOver();
        }
    }
}
