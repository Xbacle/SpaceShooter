using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [Header("Cấu hình hồ chứa")]
    [SerializeField] private GameObject prefab;
    [SerializeField] private int initialSize = 20;

    private readonly List<GameObject> pool = new List<GameObject>();

    private void Start()
    {
        // Tạo sẵn 20 viên đạn ngay từ đầu và ẩn đi
        for (int i = 0; i < initialSize; i++)
        {
            CreateNewObject();
        }
    }

    private GameObject CreateNewObject()
    {
        GameObject obj = Instantiate(prefab, transform);
        obj.SetActive(false);
        pool.Add(obj);
        return obj;
    }

    public GameObject GetPooledObject()
    {
        // Tìm viên đạn nào đang rảnh (tắt) trong hồ để tái sử dụng
        foreach (GameObject obj in pool)
        {
            if (!obj.activeInHierarchy)
            {
                return obj;
            }
        }

        // Nếu bắn quá nhanh hết sạch hồ thì tự tạo thêm 1 viên dự phòng
        return CreateNewObject();
    }
}
