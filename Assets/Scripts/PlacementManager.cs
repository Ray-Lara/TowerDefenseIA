using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class PlacementManager : MonoBehaviour
{
    GridManager grid;
    Pathfinding pathfinding;
    
    [Header("Configurações")]
    public Transform spawnPoint;
    public Transform targetPoint;
    public Color validColor = new Color(0, 1, 0, 0.5f);
    public Color invalidColor = new Color(1, 0, 0, 0.5f);

    [Header("Estoque de Torres")]
    public int towersAvailable = 3;
    public TextMeshProUGUI towersText;
    private int totalTowersThisWave;

    private GameObject currentGhost;
    private GameObject towerPrefabToBuild;
    private bool isPlacementValid;

    void Start()
    {
        grid = FindFirstObjectByType<GridManager>();
        pathfinding = FindFirstObjectByType<Pathfinding>();
        totalTowersThisWave = towersAvailable;
        UpdateUI();
    }

    void Update()
    {
        if (currentGhost != null)
        {
            UpdateGhostPosition();
        }
    }

    public void StartDragging(GameObject towerPrefab)
    {
        if (towersAvailable <= 0)
        {
            return;
        }

        towerPrefabToBuild = towerPrefab;
        currentGhost = Instantiate(towerPrefab);
        
        Collider2D col = currentGhost.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        
        Tower towerScript = currentGhost.GetComponent<Tower>();
        if (towerScript != null) towerScript.enabled = false;
    }

    public void EndDragging()
    {
        if (currentGhost == null) return;

        if (isPlacementValid && currentGhost != null)
        {
            Instantiate(towerPrefabToBuild, currentGhost.transform.position, Quaternion.identity);
            
            Unit[] enemies = FindObjectsByType<Unit>(FindObjectsSortMode.None);
            foreach (Unit enemy in enemies) enemy.UpdatePath();
            
            towersAvailable--; 
            
            UpdateUI();
            Debug.Log("Torre construída!");
        }

        Destroy(currentGhost);
        currentGhost = null;
    }

    void UpdateGhostPosition()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        Node node = grid.NodeFromWorldPoint(mousePos);

        currentGhost.transform.position = node.worldPosition;
        isPlacementValid = CheckValidity(node);
        SetGhostColor(isPlacementValid);
    }

    bool CheckValidity(Node node)
    {
        if (node == null || !node.walkable) return false;
        
        if (Physics2D.OverlapCircle(node.worldPosition, 0.4f)) return false;

        node.walkable = false;
        List<Node> path = pathfinding.FindPath(spawnPoint.position, targetPoint.position);
        node.walkable = true;

        if (path == null || path.Count == 0) return false;

        return true;
    }

    void SetGhostColor(bool isValid)
    {
        SpriteRenderer sr = currentGhost.GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = isValid ? validColor : invalidColor;
    }

    void UpdateUI()
    {
        if (towersText != null)
        {
            towersText.text = towersAvailable + "/" + totalTowersThisWave;
        }
    }

    public void AddTowers(int amount)
    {
        towersAvailable += amount;
        totalTowersThisWave = towersAvailable;
        UpdateUI();
    }
}