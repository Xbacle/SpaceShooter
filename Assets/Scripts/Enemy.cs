using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Thông số quái")]
    [SerializeField] private float moveSpeed = 2.8f;
    [SerializeField] private int maxHP = 3;
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private float bottomBound = -6.5f;

    [Header("Hiệu ứng, Âm thanh & Vật phẩm rơi")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private GameObject powerUpPrefab;
    [Range(0f, 1f)]
    [SerializeField] private float powerUpDropChance = 0.25f;

    private int currentHP;

    private void OnEnable()
    {
        // Reset máu mỗi khi quái được bật/sinh ra
        currentHP = maxHP;
    }

    private void Update()
    {
        transform.position += Vector3.down * moveSpeed * Time.deltaTime;

        if (transform.position.y < bottomBound)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP <= 0)
        {
            GameManager.Instance?.AddScore(scoreValue);

            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }
            if (explosionClip != null)
            {
                // Dùng PlayClipAtPoint vì Enemy sắp bị Destroy ngay bên dưới
                AudioSource.PlayClipAtPoint(explosionClip, transform.position);
            }

            // Rơi Power-up theo xác suất (VD: 25%)
            if (powerUpPrefab != null && Random.value <= powerUpDropChance)
            {
                Instantiate(powerUpPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            // Trả đạn về Object Pool
            other.gameObject.SetActive(false);
            TakeDamage(1);
        }
        else if (other.CompareTag("Player"))
        {
            // Đâm trực tiếp vào tàu người chơi
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            playerHealth?.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}
