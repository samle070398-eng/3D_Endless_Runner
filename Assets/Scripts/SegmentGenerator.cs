using System.Collections;
using UnityEngine;

public class SegmentGenerator : MonoBehaviour
{
    public GameObject[] segmentPrefabs;
    [SerializeField] bool isGenerating = false;

    private Transform currentEndPoint; // Lưu endpoint của segment cuối cùng
    public GameObject startSegment;

    void Start()
    {
        // Khởi tạo từ StartSegment
        if (startSegment != null)
        {
            SegmentConnector startConnector = startSegment.GetComponent<SegmentConnector>();
            if (startConnector != null && startConnector.endPoint != null)
            {
                currentEndPoint = startConnector.endPoint;
            }
            else
            {
                //Debug.LogError("StartSegment không có SegmentConnector hoặc EndPoint!");
                return;
            }
        }
        else
        {
            //Debug.LogError("Chưa gán StartSegment!");
            return;
        }

        StartCoroutine(ContinuousGeneration());
    }

    IEnumerator ContinuousGeneration()
    {
        while (true)
        {
            if (!isGenerating)
            {
                isGenerating = true;
                GenerateSegment();
                isGenerating = false;
            }
            yield return new WaitForSeconds(3);
        }
    }

    void GenerateSegment()
    {
        int randomIndex = Random.Range(0, segmentPrefabs.Length);
        GameObject prefab = segmentPrefabs[randomIndex];

        // Lấy SegmentConnector từ prefab
        SegmentConnector prefabConnector = prefab.GetComponent<SegmentConnector>();

        if (prefabConnector == null || prefabConnector.startPoint == null || prefabConnector.endPoint == null)
        {
            //Debug.LogError("Segment prefab không có đầy đủ SegmentConnector!");
            return;
        }

        if (currentEndPoint == null)
        {
            //Debug.LogError("currentEndPoint là null!");
            return;
        }

        //Debug.Log($"=== TẠO SEGMENT MỚI ===");
        //Debug.Log($"Endpoint hiện tại: {currentEndPoint.position}, Rotation: {currentEndPoint.rotation.eulerAngles}");
        //Debug.Log($"Prefab StartPoint local: {prefabConnector.startPoint.localPosition}");

        // CÁCH ĐƠN GIẢN NHẤT: Đặt segment sao cho startPoint của nó trùng với currentEndPoint
        // Tính offset từ pivot của prefab đến startPoint của nó
        Vector3 startPointWorldOffset = prefabConnector.startPoint.position - prefab.transform.position;

        // Vị trí spawn: currentEndPoint - offset
        Vector3 spawnPosition = currentEndPoint.position - startPointWorldOffset;

        // Giữ rotation của currentEndPoint (để tiếp nối hướng)
        Quaternion spawnRotation = currentEndPoint.rotation;

        //Debug.Log($"Spawn tại: {spawnPosition}, Rotation: {spawnRotation.eulerAngles}");

        // Tạo segment mới
        GameObject newSegment = Instantiate(prefab, spawnPosition, spawnRotation);

        // Lấy connector của segment vừa tạo
        SegmentConnector newConnector = newSegment.GetComponent<SegmentConnector>();
        if (newConnector != null && newConnector.endPoint != null)
        {
            // Cập nhật endpoint mới nhất
            currentEndPoint = newConnector.endPoint;
            //Debug.Log($"Endpoint mới: {currentEndPoint.position}");
        }
        else
        {
            //Debug.LogError("Segment mới không có endPoint!");
        }
    }
}