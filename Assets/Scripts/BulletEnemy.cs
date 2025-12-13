using UnityEngine;

public class BulletEnemy : MonoBehaviour
{
    [SerializeField] float speed = 1.5f;
    [SerializeField] Vector3 direction = Vector3.left;

    private const float xLimitPosition = -8;

    void Update()
    {
        transform.Translate(speed * Time.deltaTime * direction);

        if (transform.position.x < xLimitPosition)
        {
            Destroy(gameObject);
        }
    }
}
