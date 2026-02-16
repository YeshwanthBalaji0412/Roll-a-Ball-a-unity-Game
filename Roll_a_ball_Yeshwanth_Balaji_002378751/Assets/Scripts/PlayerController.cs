using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;
    private bool isGameOver = false;
    
    void Start()
    {
        // gets the rigidbody component
        rb = GetComponent<Rigidbody>();
        // sets the count to 0
        count = 0;
        // updates the count text
        SetCountText();
        // hides the win text at start
        winTextObject.SetActive(false);
    }

    void OnMove(InputValue movementValue)
    {
        // gets the keyboard movement keys for the player
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void SetCountText()
    {
        // shows the current count of the pickups
        countText.text = "Count: " + count.ToString();
        // if codition for the win scenario
        if(count >= 12)
        {
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "<size=200%><color=#FFD700><b>YOU WIN!</b></color></size>\n<size=100%><color=white>Press 'R' to Play Again</color></size>";
            // destroys the enemy when the player wins
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
            // game ends and teh movement is stopped
            isGameOver = true;
        }
    }

    void FixedUpdate()
    {
        // stops movement if the game is over
        if (isGameOver)
            return;
        
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (isGameOver) return;
        // if the player collides with the enemy or lava the game ends
        if(collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Lava"))
        {
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Collider>().enabled = false;
            if(rb != null) rb.isKinematic = true;

            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "<size=200%><color=#FF0000><b>GAME OVER</b></color></size>\n<size=100%><color=white>Press 'R' to Restart</color></size>";
            isGameOver = true;
        }
    }
    // if the player touches the pickup the count is updated or if picked up power the enemy frreezes
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
        // power up freezes the enemy for 2 seconds
        else if (other.gameObject.CompareTag("PowerUp"))
        {
            other.gameObject.SetActive(false);
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            
            foreach (GameObject enemy in enemies)
            {
                EnemyMovement enemyScript = enemy.GetComponent<EnemyMovement>();
                if (enemyScript == null) enemyScript = enemy.GetComponentInChildren<EnemyMovement>();
                if (enemyScript == null) enemyScript = enemy.GetComponentInParent<EnemyMovement>();
                
                if (enemyScript != null)
                {
                    enemyScript.Freeze(2.0f);
                }
                else
                {
                    Debug.LogWarning("Enemy found (tagged 'Enemy') but no EnemyMovement script on it, its children, or its parent: " + enemy.name);
                }
            }
        }
    }
    // if the player falls off the map the game restarts
    private void Update()
    {
        if (transform.position.y < -10.0f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        // if the player presses 'R' the game restarts
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

}
