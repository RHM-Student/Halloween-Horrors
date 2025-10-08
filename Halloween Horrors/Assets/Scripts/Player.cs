using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rb;
    public float JumpHeight;
    private bool jumping;
    private Animator animator;
    private int score=0;
    [SerializeField] private UIManager ui;
    private bool isPowerUp = false;
    private float PowerUpTime = 5;
    public float defaultPowerUpTime = 5;
    public GameObject ProjectilePrefab;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        Vector2 position = transform.position;
        if (position.y < -8.5)
        {
            position = startPosition;
        }
        else {
            position.x = position.x + (speed * Time.deltaTime * move);
             }
        transform.position = position;

        if (Input.GetKeyDown(KeyCode.F))
        {
            GameObject projectile = Instantiate(ProjectilePrefab,
                rb.position, Quaternion.identity);
            projectile pr = projectile.GetComponent<Projectile>();
            pr.Launch(new Vector2(animator.GetInteger("Direction"),0),3000,)
        }

        if (Input.GetKeyDown(KeyCode.Space) && !jumping)
        {
            rb.AddForce(new Vector2(0, Mathf.Sqrt(-2 * Physics2D.gravity.y * JumpHeight)),
                ForceMode2D.Impulse);
            jumping = true;

        }
        if (isPowerUp) 
        {
            isPowerUp = false;
            powerUpTimeRemaining = defaultPowerUpTime;
            animator.speed /= 2;
            speed /= 2;
        }

        updateanAnimation(move);
    }
    private void updateanAnimation(float move)
    {
        animator.SetFloat("Move", move);
        if(move >0)
        {
            animator.SetInteger("Direction", 1);
        }
        else if(move <0)
        {
            animator.SetInteger("Direction", -1);
        }
    }

        private void OnCollisionEnter2D(Collision2D collision)
        {
        jumping = false;

        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
        if (collision.gameObject.tag == "Speed Power-Up")
        {
            Destroy(collision.gameObject);
            speed = speed * 2;
            isPowerUp = true;
        } 

    }

        public void CollectPumpkin()
        {
        score++;
        Debug.Log("Score: " + score);
        }
        
}
