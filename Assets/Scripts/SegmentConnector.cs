using UnityEngine;

public class SegmentConnector : MonoBehaviour
{
    [Header("Connection Points")]
    public Transform startPoint;  // Điểm bắt đầu (nơi segment này bắt đầu)
    public Transform endPoint;    // Điểm kết thúc (nơi segment tiếp theo sẽ nối vào)

    [Header("Debug")]
    public bool showGizmos = true;

    void OnDrawGizmos()
    {
        if (!showGizmos) return;

        // Vẽ startpoint (màu xanh)
        if (startPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(startPoint.position, 0.5f);
            Gizmos.DrawWireCube(startPoint.position, Vector3.one);
        }

        // Vẽ endpoint (màu đỏ)
        if (endPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(endPoint.position, 0.5f);
            Gizmos.DrawWireCube(endPoint.position, Vector3.one);

            // Vẽ đường từ start đến end
            if (startPoint != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(startPoint.position, endPoint.position);
            }
        }
    }
}