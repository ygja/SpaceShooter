using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Setup")]
    [SerializeField] SpawnMode spawnMode;
    [SerializeField] Transform spawnLineTop;
    [SerializeField] Transform spawnLineBottom;
    [SerializeField] Transform[] spawnPoints;

    [Header("Enemy Setup")]
    [SerializeField] GameObject[] enemiesPrefab;
    [SerializeField] int numberOfEnemiesToSpawn = 15;
    [SerializeField] float spawnTimeInSeconds = 2f;

    private bool isSpawning = false;

    void Start()
    {
        isSpawning = true;

        if(spawnMode == SpawnMode.Line)
        {
            StartCoroutine(LineSpawing());
        }
        else if(spawnMode == SpawnMode.Points)
        {
            StartCoroutine(PointsSpawing());
        }
        else
        {
            isSpawning = false;
        }
    }

    private IEnumerator SpawnEnemies(System.Action<int> generateEnemy)
    {
        for (int i = 0; i < numberOfEnemiesToSpawn; i++)
        {
            int enemyIndex = Random.Range(0, enemiesPrefab.Length);
            
            generateEnemy(enemyIndex);

            yield return new WaitForSeconds(spawnTimeInSeconds);
        }

        isSpawning = false;
    }

    private IEnumerator PointsSpawing()
    {
        yield return SpawnEnemies(enemyIndex =>
        {
            int pointIndex = Random.Range(0, spawnPoints.Length);
            Vector3 startPosition = spawnPoints[pointIndex].position;

            Instantiate(enemiesPrefab[enemyIndex], startPosition, Quaternion.identity);
        });
    }

    private IEnumerator LineSpawing()
    {
        Vector3 lineTop = spawnLineTop.position;
        Vector3 lineBottom = spawnLineBottom.position;

        yield return SpawnEnemies(enemyIndex =>
        {
            float t = Random.Range(0f, 1f);
            Vector3 startPosition = Vector3.Lerp(lineTop, lineBottom, t);

            Instantiate(enemiesPrefab[enemyIndex], startPosition, Quaternion.identity);
        });
    }

    void Update()
    {
        if (!isSpawning)
        {
            GameManager.Instance.NextLevel();
        }
    }
}

public enum SpawnMode
{
    Line,
    Points
}
