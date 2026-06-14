using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private Transform wayPoints;
    private int currentWaypoint;
    private Animator anim;

    [Header("Components")]
    NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        // Set the initial destination right away so the agent starts moving
        if (wayPoints != null && wayPoints.childCount > 0)
        {
            agent.SetDestination(wayPoints.GetChild(currentWaypoint).position);
        }
    }

    private void Update()
    {
        // 1. Handle Animation: Check if the agent is actually moving
        // velocity.magnitude gets the current speed of the agent
        bool isMoving = agent.velocity.magnitude > 0.1f;
        anim.SetBool("isWalking", isMoving);

        // 2. Handle Waypoint Patrol
        // !agent.pathPending ensures Unity has finished calculating the path before we check the distance
        if (!agent.pathPending && agent.remainingDistance <= 0.2f)
        {
            currentWaypoint++;
            if (currentWaypoint >= wayPoints.childCount)
            {
                currentWaypoint = 0;
            }

            agent.SetDestination(wayPoints.GetChild(currentWaypoint).position);
        }
    }
}