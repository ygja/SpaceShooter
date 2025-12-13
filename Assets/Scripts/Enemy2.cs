using UnityEngine;

public class Enemy2 : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] float speed = 7f;
    [SerializeField] int destroyPoints = 20;
    [SerializeField] int dismissPoints = 5;
    
    private Vector3 linearVelocity = Vector3.left;

    private const float xLimitPosition = -8;

    private void Update()
    {
        transform.Translate(speed * Time.deltaTime * linearVelocity);

        if (transform.position.x < xLimitPosition)
        {
            GameManager.Instance.UpdateScore(dismissPoints * -1);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("BulletPlayer") || collision.CompareTag("Player"))
        {
            if (collision.CompareTag("BulletPlayer"))
            {
                Destroy(collision.gameObject);
            }

            GameManager.Instance.UpdateScore(destroyPoints);
            GameManager.Instance.PlayExplosion(transform.position);

            Destroy(gameObject);
        }
    }
}
