using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float bottomBound = -6.5f;
    [SerializeField] private AudioClip pickupClip;

    private void Update()
    {
        transform.position += Vector3.down * moveSpeed * Time.deltaTime;

        if (transform.position.y < bottomBound)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (pickupClip != null)
            {
                AudioSource.PlayClipAtPoint(pickupClip, transform.position);
            }
            PlayerController player = other.GetComponent<PlayerController>();
            player?.UpgradeWeapon();
            Destroy(gameObject);
        }
    }
}
