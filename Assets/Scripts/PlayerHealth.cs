using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Máu phi thuyền")]
    [SerializeField] private int maxHP = 3;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private AudioClip explosionClip;

    private int currentHP;

    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;

    private void Awake()
    {
        currentHP = maxHP;
    }

    private void Start()
    {
        GameManager.Instance?.UpdateHP(currentHP, maxHP);
    }

    public void TakeDamage(int damage)
    {
        currentHP = Mathf.Max(0, currentHP - damage);
        GameManager.Instance?.UpdateHP(currentHP, maxHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
        if (explosionClip != null)
        {
            AudioSource.PlayClipAtPoint(explosionClip, transform.position);
        }
        GameManager.Instance?.GameOver();
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            other.gameObject.SetActive(false);
            TakeDamage(1);
        }
    }
}
