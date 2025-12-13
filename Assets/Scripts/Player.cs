using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] UnityEngine.UI.Image healthBarImage;
    [SerializeField] int lifes = 3;
    [SerializeField] ParticleSystem explosionParticle;

    [Header("Movement")]
    [SerializeField] float maxSpeed = 3f;
    [SerializeField] float acceleration = 6f;

    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;

    [Header("Controls")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;

    [Header("Respawn")]
    [SerializeField] float respawnDelay = 2f;

    private Vector2 startPosition;
    private Vector2 rawMove;
    private Vector2 currentVelocity = Vector2.zero;
    private AudioManager audioManager;
    private Transform explosionParticleTransform;

    private const float rawMoveThresholdForBraking = 0.1f;
    private float maxLifes = 3;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        explosionParticleTransform = explosionParticle.GetComponent<Transform>();
    }

    private void Start()
    {
        startPosition = transform.position;
        maxLifes = lifes;
    }

    private void OnEnable()
    {
        move.action.Enable();
        shoot.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shoot.action.performed += OnShoot;
    }

    void Update()
    {
        if(rawMove.magnitude < rawMoveThresholdForBraking)
        {
            currentVelocity *= 0.01f * Time.deltaTime;
        }

        currentVelocity += acceleration * Time.deltaTime * rawMove;

        float linearVelocity = Mathf.Clamp(currentVelocity.magnitude, 0, maxSpeed);
        currentVelocity = currentVelocity.normalized * linearVelocity;

        transform.Translate(currentVelocity * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("BulletEnemy") || collision.CompareTag("Enemy"))
        {
            if (collision.CompareTag("BulletEnemy"))
            {
                Destroy(collision.gameObject);
            }
            
            lifes -= 1;
            healthBarImage.fillAmount = lifes / maxLifes;

            audioManager.PlaySoundEfect(audioManager.explosion);
            explosionParticleTransform.position = transform.position;
            explosionParticle.Play();

            if(lifes <= 0)
            {
                GameManager.Instance.GameOver();
            }
            else
            {
                GameManager.Instance.RestartPlayer(startPosition, respawnDelay);
            }
        }
    }

    private void OnDisable()
    {
        move.action.Disable();
        shoot.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shoot.action.performed -= OnShoot;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        rawMove = context.ReadValue<Vector2>();
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        if (!GameManager.Instance.IsGameOver && !GameManager.Instance.IsPaused)
        {
            audioManager.PlaySoundEfect(audioManager.shoot);
            Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        }
    }
}
