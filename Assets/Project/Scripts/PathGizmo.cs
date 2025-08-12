using UnityEngine;

public class PathGizmo : MonoBehaviour
{
    public Color color = Color.cyan;
    void OnDrawGizmos()
    {
        Gizmos.color = color;
        var pts = GetComponentsInChildren<Transform>();
        for (int i = 1; i < pts.Length - 1; i++)
        {
            Gizmos.DrawSphere(pts[i].position, 0.05f);
            Gizmos.DrawLine(pts[i].position, pts[i + 1].position);
        }
    }
}
