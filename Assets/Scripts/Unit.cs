using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Unit : MonoBehaviour
{
    public Transform target; 
    public float speed = 5;  
    
    List<Node> path;
    Pathfinding pathfinding;
    public int damageToCore = 1;
    public bool isDead = false;

    void Start()
    {
        pathfinding = FindFirstObjectByType<Pathfinding>();
        InvokeRepeating("UpdatePath", 0f, 0.5f); 
    }

    public void UpdatePath()
    {
        if (isDead) return;
        path = pathfinding.FindPath(transform.position, target.position);
        
        if (path != null && path.Count > 0)
        {
            StopCoroutine("FollowPath");
            StartCoroutine("FollowPath");
        }
    }

    IEnumerator FollowPath()
    {
        if (path.Count == 0) yield break;

        int targetIndex = 0;
          
        if (path.Count > 1 && Vector3.Distance(transform.position, path[0].worldPosition) < 0.3f) 
        {
            targetIndex = 1; 
        }

        Vector3 currentWaypoint = path[targetIndex].worldPosition;

        while (true)
        {
            if (isDead) yield break;
            if (Vector3.Distance(transform.position, currentWaypoint) < 0.05f)
            {
                targetIndex++;
                if (targetIndex >= path.Count)
                {
                    ReachGoal(); 
                    yield break;
                }
                currentWaypoint = path[targetIndex].worldPosition;
            }

            transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, speed * Time.deltaTime);
            yield return null;
        }
    }

    void ReachGoal()
    {
        if (target != null)
        {
            CoreHealth core = target.GetComponent<CoreHealth>();
            
            if (core != null)
            {
                core.TakeDamage(damageToCore);
            }
            else
            {
                Debug.LogWarning("O Orc chegou no alvo, mas o alvo não tem o script 'CoreHealth'!");
            }
        }

        Destroy(gameObject);
    }
}