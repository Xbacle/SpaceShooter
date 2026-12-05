using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 2f;
    [SerializeField] private float tileHeight = 10f;

    private void Update()
    {
        transform.position += Vector3.down * scrollSpeed * Time.deltaTime;

        // Khi tấm nền trôi hết xuống dưới màn hình, nhảy vòng lên nối đuôi tấm còn lại
        if (transform.position.y <= -tileHeight)
        {
            transform.position += Vector3.up * (tileHeight * 2f);
        }
    }
}
