using TMPro;
using UnityEngine;

public class Point : MonoBehaviour
{
    [SerializeField] private TextMeshPro txtPoint;
    [SerializeField] private MeshRenderer meshRenderer;

    public void SetPoint(Vertices vertices)
    {
        gameObject.Show();
        meshRenderer.sortingLayerName = "Point";
        meshRenderer.sortingOrder = 10;
        transform.position = vertices.position;
        txtPoint.text = (vertices.id);
    }
}