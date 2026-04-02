using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Opponent_AI : MonoBehaviour
{
    Rigidbody2D rb;
    GameObject ball;
    
    [Header("Movement Settings")]
    [SerializeField] float speed = 11f; // Sedikit di bawah player biar adil

    [Header("Difficulty Settings")]
    [Range(0.1f, 1f)]
    [SerializeField] float accuracy = 0.85f; // Kita set agak tinggi biar gak cupu
    [SerializeField] float reactionDelay = 0.15f; // Jeda tipis biar kerasa kyk refleks orang

    float targetY;
    float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ball = GameObject.FindGameObjectWithTag("ball");
    }

    void FixedUpdate()
    {
        if (ball == null)
        {
            ball = GameObject.FindGameObjectWithTag("ball");
            return;
        }

        // Timer untuk "berpikir"
        timer -= Time.fixedDeltaTime;
        if (timer <= 0)
        {
            // Menghitung margin of error
            // Semakin tinggi accuracy (mendekati 1), semakin dekat dia ngejar bola
            float errorRange = (1f - accuracy) * 1.2f; 
            targetY = ball.transform.position.y + Random.Range(-errorRange, errorRange);
            
            timer = reactionDelay;
        }

        // Eksekusi gerakan
        float diff = targetY - transform.position.y;
        
        if (Mathf.Abs(diff) > 0.2f) // Threshold biar gak gemeteran
        {
            float direction = Mathf.Sign(diff);
            rb.linearVelocity = new Vector2(0, direction * speed);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}