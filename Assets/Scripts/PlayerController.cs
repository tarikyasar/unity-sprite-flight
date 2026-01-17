using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour {
    
    public float thrustForce = 1f;
    public float maxSpeed = 5f;
    
    Rigidbody2D rb;
    
    private float elapsedTime = 0f;
    private float score = 0f;
    public float scoreMultiplier = 10f;
    
    public UIDocument uiDocument;

    private Label scoreText;
    private Label highScoreText;

    public GameObject explosionEffect;
    public GameObject boosterFlame;
    
    private Button restartButton;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");
        restartButton.style.display = DisplayStyle.None;
        highScoreText.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;
        boosterFlame.SetActive(false);
    }

    // Update is called once per frame
    void Update() {
        UpdateScore();

        MovePlayer();
    }

    private void UpdateScore() {
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        scoreText.text = "Score: " + score;
    }

    private void MovePlayer() {
        if (Mouse.current.leftButton.isPressed) {
            Debug.Log(Mouse.current.leftButton.wasPressedThisFrame);
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = (mousePosition - transform.position).normalized;
            
            transform.up = direction;
            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude > maxSpeed) {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
        
        if (Mouse.current.leftButton.wasPressedThisFrame) {
            boosterFlame.SetActive(true);
        } else if (Mouse.current.leftButton.wasReleasedThisFrame) {
            boosterFlame.SetActive(false);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        Destroy(gameObject);
        Instantiate(explosionEffect, transform.position, transform.rotation);
        restartButton.style.display = DisplayStyle.Flex;
        highScoreText.style.display = DisplayStyle.Flex;
    }

    void ReloadScene() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
