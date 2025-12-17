using UnityEngine;
using UnityEngine.EventSystems;

public class TowerDragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public GameObject towerPrefab;
    
    private PlacementManager placementManager;

    void Start()
    {
        placementManager = FindFirstObjectByType<PlacementManager>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Começou a arrastar!");
        placementManager.StartDragging(towerPrefab);
    }

    public void OnDrag(PointerEventData eventData)
    {
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        placementManager.EndDragging();
    }
}