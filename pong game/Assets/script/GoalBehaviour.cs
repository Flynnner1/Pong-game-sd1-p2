using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GoalBehaviour : MonoBehaviour
{
    public int score = 0;
    public int goalSide;
    public TMP_Text scoreText;
    public BallMovement ballScript1;
    public BallMovement ballScript2;
    public GameManager managementScript;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    

    void OnCollisionEnter2D(Collision2D col)
    {
        score++;
        scoreText.text = score.ToString();
        ballScript1.ResetBall(goalSide);
        ballScript2.ResetBall(goalSide);

        if (score == 4)
        {
            managementScript.GameEnd();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
