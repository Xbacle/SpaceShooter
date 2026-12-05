using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Cài đặt đạn")]
    [SerializeField] private float speed = 14f;
    [SerializeField] private Vector3 moveDirection = Vector3.up;
    [SerializeField] private float topBound = 6.5f;
    [SerializeField] private float bottomBound = -6.5f;

    private void Update()
    {
        transform.position += moveDirection * speed * Time.deltaTime;

        // Bay ra khỏi màn hình thì TẮT (trả về Pool) thay vì Destroy
        if (transform.position.y > topBound || transform.position.y < bottomBound)
        {
            gameObject.SetActive(false);
        }
    }
}
