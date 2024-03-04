using TMPro;
using UnityEngine;

public class Point : MonoBehaviour
{
    [SerializeField] private TextMeshPro txtPoint;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public void SetPoint(Vertices vertices, ColorLevel colorLevel)
    {
        gameObject.Show();
        meshRenderer.sortingLayerName = "Point";
        meshRenderer.sortingOrder = 10;
        transform.position = vertices.position;
        txtPoint.text = (vertices.id);

        Debug.Log(colorLevel.vertex);
        if (ColorUtility.TryParseHtmlString(colorLevel.vertex, out var newCol))
        {
            spriteRenderer.color = newCol;
        }
    }
}