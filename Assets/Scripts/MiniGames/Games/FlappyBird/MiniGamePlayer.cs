using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniGamePlayer : MonoBehaviour
{
    Animator animator;
    Rigidbody2D rb;

    public float falpForce = 6f;
    public float forwardSpeed = 3f;
    public bool isDead = false;
    public bool godMode = false;

    bool isFlap = false;
    MiniGameManager miniGameManager = null;

    void Start()
    {
        miniGameManager = MiniGameManager.Instance;
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
        {
            Debug.LogError("애니메이터 오류");
        }
        if (rb == null)
        {
            Debug.LogError("Rigidbody 오류");
        }
    }

    void Update()
    {
        if (!miniGameManager.IsGameActive())
            return;

        if (!isDead)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                isFlap = true;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!miniGameManager.IsGameActive() || isDead)
            return;

        Vector3 velocity = rb.velocity;
        velocity.x = forwardSpeed;

        if (isFlap)
        {
            velocity.y += falpForce;
            isFlap = false;
        }

        rb.velocity = velocity;

        float angle = Mathf.Clamp((rb.velocity.y * 10f), -90, 90);
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (godMode || isDead)
            return;

        if (animator != null)
        {
            animator.SetInteger("IsDie", 1);
        }

        isDead = true;
        miniGameManager.GameOver();
    }
}
