using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    public Transform[] patrolPoints;
    private int currentPatrolIndex = 0;
    public Transform target;

    public float detectionRange = 15f;
    public float shootInterval = 1.5f;
    private float lastShotTime;

    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 2f;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if(patrolPoints.Length > 0)
        {
            agent.destination = patrolPoints[currentPatrolIndex].position;
        }
        lastShotTime = -shootInterval;   

    }

    void Update()
    {
        Patrol();
        if (target != null)
        {
            agent.SetDestination(target.position);
            float distanceToTarget = Vector3.Distance(transform.position, target.position);
            if(distanceToTarget <= detectionRange)
            {
                agent.SetDestination(target.position);
                TryShootAtTarget();
            }
        }
        else
        {
            if(!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                NextPatrolPoints();
            }
        }
    }

    void Move(Vector3 direction)
    {

    }

    private void Patrol()
    {
        if(patrolPoints.Length == 0) return;

        if(!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            NextPatrolPoints();
        }
    }

    private void TryShootAtTarget()
    {
        if(Time.time - lastShotTime >= shootInterval)
        {
            Shoot();
            lastShotTime = Time.time;
        }
    }

    private void NextPatrolPoints()
    {
        if (patrolPoints.Length == 0) return;
        {
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            agent.destination = patrolPoints[currentPatrolIndex].position;
        } 
    }

    public void Shoot()
    {
        if(bulletPrefab != null && firePoint != null && target !=null)
        {
            Vector3 direction = (target.position - firePoint.position).normalized;
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(direction));
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = direction * bulletSpeed;
            }
        }
    }


}
