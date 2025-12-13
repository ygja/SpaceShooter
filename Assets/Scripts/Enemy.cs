using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] float speed = 2f;
    [SerializeField] Vector3 linearVelocity = Vector3.left;
    [SerializeField] int destroyPoints = 10;
    [SerializeField] int dismissPoints = 2;
    
    [Header("Bullet Setup")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] int fireDelayInSeconds = 2;

    private float fireDelay = 0f;

    private void Update()
    {
        Move();
        Fire();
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

    private void Move()
    {
        transform.Translate(speed * Time.deltaTime * linearVelocity);

        if (transform.position.x < -4)
        {
            linearVelocity = Vector3.right;
        }

        if (transform.position.x > 9)
        {
            GameManager.Instance.UpdateScore(dismissPoints * -1);
            Destroy(gameObject);
        }
    }

    private void Fire()
    {
        fireDelay -= Time.deltaTime;

        if(fireDelay <= 0)
        {
            fireDelay = fireDelayInSeconds;
            Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        }
    }
}
