using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] int nextLevel;
    [SerializeField] GameObject player;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] InputActionReference pause;
    [SerializeField] ParticleSystem explosionParticle;

    public bool IsPaused => isPaused;
    public bool IsGameOver => isGameOver;

    private bool isPaused;
    private bool isGameOver;
    private int score = 0;
    private float timer = 0;
    private AudioManager audioManager;
    private Transform explosionParticleTransform;

    public static GameManager Instance { get; private set; }

    private const float aSecond = 1f;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        Instance.audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        explosionParticleTransform = explosionParticle.GetComponent<Transform>();
    }

    private void OnEnable()
    {
        pause.action.Enable();

        pause.action.performed += OnPausePerform;
    }

    private void Start()
    {
        UpdateScoreText(score);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if(timer >= aSecond)
        {
            timer = 0;
            // Add a point per second in game
            UpdateScore(1);
        }
    }

    private void OnDisable()
    {
        pause.action.Disable();

        pause.action.performed -= OnPausePerform;
    }

    public void UpdateScore(int points)
    {
        score += points;
        
        UpdateScoreText(score);
    }

    public void OnPause()
    {
        UpdateGameState();
        ShowPausePanel();
    }

    public void GameOver()
    {
        isGameOver = true;
        Destroy(player);
        gameOverPanel.SetActive(true);
        audioManager.Play(audioManager.gameOver);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(nextLevel);
    }

    public void RestartPlayer(Vector2 startPosition, float respawnDelay)
    {
        StartCoroutine(RespawnPlayer(startPosition, respawnDelay));
    }

    public void PlayExplosion(Vector2 position)
    {
        explosionParticleTransform.position = position;
        explosionParticle.Play();
        audioManager.PlaySoundEfect(audioManager.explosion);
    }

    private void OnPausePerform(InputAction.CallbackContext context)
    {
        if (isGameOver)
        {
            return;
        }

        UpdateGameState();
        ShowPausePanel();
    }

    private void UpdateGameState()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    private void ShowPausePanel()
    {
        if (isPaused)
        {
            pausePanel.SetActive(true);
        }
        else
        {
            pausePanel.SetActive(false);
        }
    }

    private void UpdateScoreText(int score)
    {
        scoreText.text = $"Score: {score}";
    }

    private IEnumerator RespawnPlayer(Vector2 startPosition, float respawnDelay)
    {
        player.SetActive(false);

        yield return new WaitForSeconds(respawnDelay);

        player.GetComponent<Transform>().position = startPosition;
        player.SetActive(true);
    }
}
