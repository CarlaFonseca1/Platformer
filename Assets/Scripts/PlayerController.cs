using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed, jumpForce = 4;
    public bool grounded = true;
    public TMP_Text coinText;
    public TMP_Text lifeText;
    public int coinsCollected = 0;
    public int loseLife = 5;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lifeText.text = loseLife.ToString();

    }
    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && grounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            grounded = false;
        }

        if (Input.GetKeyDown(KeyCode.W) && grounded)
        {
            Debug.Log("I pressed W, im walking forward.");
            rb.AddForce(Vector2.up * speed, ForceMode2D.Impulse);
            grounded = false;


        }
        else if (Input.GetKeyDown(KeyCode.A) && grounded)
        {
            Debug.Log("I pressed A, but im not pressing it anymore");
            rb.AddForce(Vector2.left * speed, ForceMode2D.Impulse);

        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("I pressed S, im walking backwards.");
            rb.AddForce(Vector2.down * speed, ForceMode2D.Impulse);


        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            Debug.Log("I pressed D, im walking to the right.");
            rb.AddForce(Vector2.right * speed, ForceMode2D.Impulse);

        }

        if (Input.GetKeyDown(KeyCode.A) && Input.GetKeyDown(KeyCode.D) && grounded)
        {
            Debug.Log("Im rolling.");
            rb.AddForce(Vector2.up * 2, ForceMode2D.Impulse);
            grounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        grounded = true;

        if (other.gameObject.CompareTag("Enemy"))
        {
            loseLife--;
            lifeText.text = loseLife.ToString();

            if (loseLife <= 0)
            {
                RestartGame();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            coinsCollected++;
            coinText.text = coinsCollected.ToString();
        }
        else if (other.CompareTag("Enemy"))
        {
            loseLife--;
            lifeText.text = loseLife.ToString();

            if (loseLife <= 0)
            {
                RestartGame();
            }
            
        }
    }
}
