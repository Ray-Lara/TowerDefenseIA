using UnityEngine;
using System.Collections.Generic;

public class PathVisualizer : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private Pathfinding pathfinding;

    [Header("Referências")]
    public Transform spawnPoint;
    public Transform targetPoint;

    [Header("Animação")]
    public float animationSpeed = 2f;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        pathfinding = FindFirstObjectByType<Pathfinding>();
        
        InvokeRepeating("DrawPath", 0f, 0.2f);
    }

    void Update()
    {
        if (lineRenderer.enabled)
        {
            lineRenderer.material.mainTextureOffset = new Vector2(-Time.time * animationSpeed, 0);
        }
    }

    public void SetActive(bool isActive)
    {
        lineRenderer.enabled = isActive;
        
        if (isActive)
        {
            DrawPath();
        }
    }

    void DrawPath()
    {
        if (!lineRenderer.enabled || pathfinding == null) return;

        List<Node> path = pathfinding.FindPath(spawnPoint.position, targetPoint.position);

        if (path != null && path.Count > 0)
        {
            lineRenderer.positionCount = path.Count;
            for (int i = 0; i < path.Count; i++)
            {
                Vector3 pos = path[i].worldPosition;
                pos.z = -0.1f; 
                lineRenderer.SetPosition(i, pos);
            }
        }
        else
        {
            lineRenderer.positionCount = 0;
        }
    }
}