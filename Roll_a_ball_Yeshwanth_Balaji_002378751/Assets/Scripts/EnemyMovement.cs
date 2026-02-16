using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    // reference to the player's transform
    public Transform player;
    // NavmeshAgent component for AI movement
    private NavMeshAgent navMeshAgent;
    // boolean to check if the enemy is frozen
    private bool isFrozen = false;

    void Start()
    {
        // NavmeshAgent component attached to the enemy
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // if the player is found and the enemy is not frozen
        if(player != null && !isFrozen)
        {
            navMeshAgent.SetDestination(player.position);
        }
    }
    // method to freeze the enemy
    public void Freeze(float duration)
    {
        if (!isFrozen)
        {
            StartCoroutine(FreezeRoutine(duration));
        }
    }
    // freezes the enemy for a particular duration
    private IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;// the status updates to frozen for a check
        navMeshAgent.isStopped = true; // stops the enemy from moving 
        yield return new WaitForSeconds(duration);// waits for some time
        navMeshAgent.isStopped = false;// the enemy moves again
        isFrozen = false;// the status updates to not frozen
    }
}