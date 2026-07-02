using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    public int playerNumber = 1;
    private int pedalSpeed = 7;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W) && playerNumber == 1 && transform.position.y <= 5f)
        {
            transform.position = transform.position + new Vector3(0, pedalSpeed * Time.deltaTime, 0);
        }
        else if (Input.GetKey(KeyCode.S) && playerNumber == 1 && transform.position.y >= -5f)
        {
            transform.position = transform.position + new Vector3(0, -pedalSpeed * Time.deltaTime, 0);
        }
        //if (Input.GetKey(KeyCode.D) && playerNumber == 1)
        //{
        //    transform.position = transform.position + new Vector3(pedalSpeed * Time.deltaTime, 0, 0);
        //}
        //else if (Input.GetKey(KeyCode.A) && playerNumber == 1)
        //{
        //    transform.position = transform.position + new Vector3(-pedalSpeed * Time.deltaTime, 0, 0);
        //}

        if (Input.GetKey(KeyCode.UpArrow) && playerNumber == 2 && transform.position.y <= 5f)
        {
            transform.position = transform.position + new Vector3(0, pedalSpeed * Time.deltaTime, 0);
        }
        else if (Input.GetKey(KeyCode.DownArrow) && playerNumber == 2 && transform.position.y >= -5f)
        {
            transform.position = transform.position + new Vector3(0, -pedalSpeed * Time.deltaTime, 0);
        }
        //if (Input.GetKey(KeyCode.RightArrow) && playerNumber == 2)
        //{
        //    transform.position = transform.position + new Vector3(pedalSpeed * Time.deltaTime, 0, 0);
        //}
        //else if (Input.GetKey(KeyCode.LeftArrow) && playerNumber == 2)
        //{
        //    transform.position = transform.position + new Vector3(-pedalSpeed * Time.deltaTime, 0, 0);
        //}

        if (Input.GetKey(KeyCode.W) && playerNumber == 3 && transform.position.y <= 5f)
        {
            transform.position = transform.position + new Vector3(0, pedalSpeed * Time.deltaTime, 0);
        }
        else if (Input.GetKey(KeyCode.S) && playerNumber == 3 && transform.position.y >= -5f)
        {
            transform.position = transform.position + new Vector3(0, -pedalSpeed * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.D) && playerNumber == 3 && transform.position.x <= 9f)
        {
            transform.position = transform.position + new Vector3(pedalSpeed * Time.deltaTime, 0, 0);
        }

        else if (Input.GetKey(KeyCode.A) && playerNumber == 3 && transform.position.x >= -9f)
        {
            transform.position = transform.position + new Vector3(-pedalSpeed * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.UpArrow) && playerNumber == 4 && transform.position.y <= 5f)
        {
            transform.position = transform.position + new Vector3(0, pedalSpeed * Time.deltaTime, 0);
        }
        else if (Input.GetKey(KeyCode.DownArrow) && playerNumber == 4 && transform.position.y >= -5f)
        {
            transform.position = transform.position + new Vector3(0, -pedalSpeed * Time.deltaTime, 0);
        }

        if (Input.GetKey(KeyCode.RightArrow) && playerNumber == 4 && transform.position.x <= 9f)
        {
            transform.position = transform.position + new Vector3(pedalSpeed * Time.deltaTime, 0, 0);
        }
        else if (Input.GetKey(KeyCode.LeftArrow) && playerNumber == 4 && transform.position.x >= -9f)
        {
            transform.position = transform.position + new Vector3(-pedalSpeed * Time.deltaTime, 0, 0);
        }
    }
    public void ResetPadleLeft()
    {
        if (playerNumber == 1)
        {
            transform.position = new Vector3(-7.5f, 0, 0);
        }
    }
    public void ResetPadleRight()
    {
        if (playerNumber == 2)
        {
            transform.position = new Vector3(7.5f, 0, 0);
        }
    }
}
