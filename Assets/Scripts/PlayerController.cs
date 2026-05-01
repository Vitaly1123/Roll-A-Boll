using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float movementX;
    private float movementY;

    [Header("Movement")]
    public float acceleration = 10f;
    public float maxNormalSpeed = 5f;
    public float maxSprintSpeed = 10f;
    public float jumpForce = 5f;

    [Header("Health System")]
    public int maxHealth = 3;
    private int currentHealth;
    public float knockbackForce = 10f;

    [Header("Fall Death")]
    public float fallDeathY = -5f;
    [Header("Collectibles")]
    private int count;

    [Header("Audio")]
    public AudioClip pickupSound;
    public AudioClip jumpSound;
    public AudioClip hitSound;
    public AudioClip loseSound;
    public AudioClip winSound;
    private AudioSource audioSource;

    [Header("UI & Menus")]
    public TextMeshProUGUI countText;
    public TextMeshProUGUI healthText;
    public MenuManager menuManager;

    private bool isSprinting = false;
    private bool isGrounded = true;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        count = 0;
        currentHealth = maxHealth;

        UpdateUI();
    }

    void Update()
    {
        if (!isDead && transform.position.y < fallDeathY)
        {
            LoseGame();
        }
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;

            if (jumpSound != null) audioSource.PlayOneShot(jumpSound);
        }
    }

    void OnSprint(InputValue value)
    {
        isSprinting = value.isPressed;
    }

    private void FixedUpdate()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 0.6f);

        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * acceleration);

        float currentMaxSpeed = isSprinting ? maxSprintSpeed : maxNormalSpeed;

        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (horizontalVelocity.magnitude > currentMaxSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * currentMaxSpeed;
            rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;

            if (pickupSound != null) audioSource.PlayOneShot(pickupSound);

            UpdateUI();

            if (count >= 11)
            {
                WinGame();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(collision.transform.position);
        }
    }

    void TakeDamage(Vector3 enemyPosition)
    {
        currentHealth--;

        if (hitSound != null) audioSource.PlayOneShot(hitSound);

        UpdateUI();

        if (currentHealth <= 0)
        {
            LoseGame();
        }
        else
        {
            Vector3 knockbackDirection = (transform.position - enemyPosition).normalized;
            knockbackDirection.y = 0.5f;

            rb.linearVelocity = Vector3.zero;
            rb.AddForce(knockbackDirection * knockbackForce, ForceMode.Impulse);
        }
    }

    void UpdateUI()
    {
        if (countText != null) countText.text = "Count: " + count.ToString();
        if (healthText != null) healthText.text = "HP: " + currentHealth.ToString();
    }

    void WinGame()
    {
        isDead = true;
        if (winSound != null) audioSource.PlayOneShot(winSound);
        menuManager.ShowEndMenu(true, count);

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies) { Destroy(enemy); }
    }

    void LoseGame()
    {
        isDead = true; 
        if (loseSound != null) audioSource.PlayOneShot(loseSound);
        menuManager.ShowEndMenu(false, count);
        gameObject.SetActive(false);
    }
}