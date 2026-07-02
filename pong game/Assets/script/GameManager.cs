using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public BallMovement ballScript;
    public GameObject gameOverScreen;
    public TMP_Text leftScoreText;
    public TMP_Text rightScoreText;
    public GoalBehaviour leftGoalBehaviour;
    public GoalBehaviour rightGoalBehaviour;
    public PlayerMovement PadleLocation1;
    public PlayerMovement PadleLocation2;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void GameEnd()
    {
        gameOverScreen.SetActive(true);
    }

    public void ResetGame()
    {
        gameOverScreen.SetActive(false);
        leftGoalBehaviour.score = 0;
        rightGoalBehaviour.score = 0;
        leftScoreText.text = "0";
        rightScoreText.text = "0";
        ballScript.ResetBall(-1);
        PadleLocation1.ResetPadleLeft();
        PadleLocation2.ResetPadleRight();
    }

    

}