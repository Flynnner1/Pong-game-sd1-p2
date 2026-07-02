using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BallMovement : MonoBehaviour
{
    private int ballSpeed = 5;
    private float direction;
    private Rigidbody2D rb;
    // Start is called before the first frame update    
        void Start()
        {
          rb = GetComponent<Rigidbody2D>();
          rb.velocity = ballSpeed * new Vector2(1f, UnityEngine.Random.Range(-1f, 1f)).normalized;
        }

         // Update is called once per frame
        void Update()
        {
            
        }
        public void ResetBall(int spawnDirection)
        {
            transform.position = Vector2.zero;
            rb.velocity = ballSpeed * new Vector2(spawnDirection, UnityEngine.Random.Range(-1f, 1f)).normalized;
        }
}
