using UnityEngine;

public class ArrowView : MonoBehaviour
{
    [SerializeField] private GameObject arrowHead;
    [SerializeField] private LineRenderer lineRenderer;

    private Transform startPoint;

    private void Update()
    {
        if (startPoint == null)
            return;

        Vector3 startPos = startPoint.position;
        Vector3 endPos = MouseUtil.GetMousePositionInWorldSpace();
        Vector3 dir = (endPos - startPos).normalized;

        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos - dir * 0.5f);
        arrowHead.transform.position = endPos;
        arrowHead.transform.right = dir;
    }

    public void SetupArrow(Transform point)
    {
        startPoint = point;
        lineRenderer.SetPosition(0, startPoint.position);
        lineRenderer.SetPosition(1, MouseUtil.GetMousePositionInWorldSpace());
    }
}
