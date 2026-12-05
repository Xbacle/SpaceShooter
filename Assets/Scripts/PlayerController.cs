using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Di chuyển")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float paddingLeftRight = 0.45f;
    [SerializeField] private float paddingTopBottom = 0.55f;

    [Header("Bắn đạn")]
    [SerializeField] private ObjectPool bulletPool;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.18f;
    [SerializeField] private int maxBulletLevel = 3;

    [Header("Âm thanh")]
    [SerializeField] private AudioClip shootClip;

    private AudioSource audioSource;
    private Vector2 minBounds;
    private Vector2 maxBounds;
    private float nextFireTime;
    private int bulletLevel = 1;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        InitBounds();
    }

    private void Update()
    {
        Move();
        HandleShooting();
    }

    private void InitBounds()
    {
        // Lấy tọa độ 2 góc chéo của màn hình Camera hiện tại (tự đúng trên mọi tỉ lệ 9:16, 3:4, 9:20)
        Camera mainCam = Camera.main;
        minBounds = mainCam.ViewportToWorldPoint(new Vector2(0f, 0f));
        maxBounds = mainCam.ViewportToWorldPoint(new Vector2(1f, 1f));
    }

    private void Move()
    {
        // Đọc phím WASD hoặc 4 phím mũi tên (-1, 0, 1)
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Chuẩn hóa vector (.normalized) để đi chéo không bị nhanh hơn đi thẳng
        Vector3 moveDir = new Vector2(moveX, moveY).normalized;
        Vector3 nextPos = transform.position + moveDir * moveSpeed * Time.deltaTime;

        // Kẹp vị trí tàu nằm gọn trong khung màn hình
        nextPos.x = Mathf.Clamp(nextPos.x, minBounds.x + paddingLeftRight, maxBounds.x - paddingLeftRight);
        nextPos.y = Mathf.Clamp(nextPos.y, minBounds.y + paddingTopBottom, maxBounds.y - paddingTopBottom);

        transform.position = nextPos;
    }

    private void HandleShooting()
    {
        if (bulletPool == null) return;

        // Giữ phím Space hoặc Chuột trái để bắn liên thanh theo nhịp fireRate
        bool isPressingFire = Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0);
        if (isPressingFire && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Fire();
        }
    }

    private void Fire()
    {
        Vector3 centerPos = firePoint != null ? firePoint.position : transform.position + Vector3.up * 0.6f;

        if (bulletLevel == 1)
        {
            SpawnBullet(centerPos);
        }
        else if (bulletLevel == 2)
        {
            SpawnBullet(centerPos + Vector3.left * 0.18f);
            SpawnBullet(centerPos + Vector3.right * 0.18f);
        }
        else
        {
            SpawnBullet(centerPos);
            SpawnBullet(centerPos + Vector3.left * 0.25f);
            SpawnBullet(centerPos + Vector3.right * 0.25f);
        }

        if (audioSource != null && shootClip != null)
        {
            audioSource.PlayOneShot(shootClip);
        }
    }

    private void SpawnBullet(Vector3 spawnPos)
    {
        GameObject bullet = bulletPool.GetPooledObject();
        bullet.transform.position = spawnPos;
        bullet.SetActive(true);
    }

    public void UpgradeWeapon()
    {
        bulletLevel = Mathf.Min(maxBulletLevel, bulletLevel + 1);
    }
}
