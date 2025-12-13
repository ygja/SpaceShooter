using UnityEngine;

public class BulletPlayer : MonoBehaviour
{
    [SerializeField] float speed = 1.5f;
    [SerializeField] Vector3 direction = Vector3.right;

    private const float xLimitPosition = 9;

    void Update()
    {
        transform.Translate(speed * Time.deltaTime * direction);

        if (transform.position.x > xLimitPosition)
        {
            Destroy(gameObject);
        }
    }
}
