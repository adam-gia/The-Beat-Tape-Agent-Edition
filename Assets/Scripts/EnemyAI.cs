using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private Animator animator;
   
    public Transform player;

    public LayerMask whatIsPlayer, whatIsWall;
    public float radius, angle;
     
    public float timeBetweenAttacks, responseTime;
    bool alreadyAttacked;

    private bool playerInAttackRange;
    private bool playerInAimRange;

    public int damage;

    public ParticleSystem[] muzzleFlash;
    public TrailRenderer tracerEffect;
    public Transform attackPoint;
    public Transform targetPoint;
    //public GameObject targetObject;

    [SerializeField] private GameObject bulletPrefab;

    private int health;

    [SerializeField] private GameObject dropPowerUP;

    private void Awake()
    {
        //player = GameObject.Find("player 1").transform;
        animator = GetComponent<Animator>();
        health = 100;
        StartCoroutine(FOVRoutine());
    }

    private IEnumerator FOVRoutine()
    {   
        WaitForSeconds wait = new WaitForSeconds(responseTime);

        while (true)
        {
            yield return wait;
            FieldOfViewCheck();
        }
    }

    private void FieldOfViewCheck()
    {
            
        Collider[] rangeChecks = Physics.OverlapSphere(attackPoint.position, radius, whatIsPlayer);

        if (rangeChecks.Length != 0)
        {
            playerInAimRange = true;

            Transform target = rangeChecks[0].transform;

            target.position.Set(target.position.x, 1.5f, target.position.z);
           
            Vector3 directionToTarget = (target.position - attackPoint.position).normalized;

            if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector3.Distance(attackPoint.position, target.position);

                if (!Physics.Raycast(attackPoint.position, directionToTarget, distanceToTarget, whatIsWall))
                {

                    Invoke(nameof(isInRange), responseTime);
                }
                else
                {
                    //Debug.Log("WALL!");
                    playerInAttackRange = false;
                }
            }
            else
            {
                playerInAttackRange = false;
                
            }
        }
        else if (playerInAttackRange)
            playerInAttackRange = false;

        if (rangeChecks.Length == 0)
        {
            playerInAimRange = false;
        }
    }

    private void isInRange()
    {
        playerInAttackRange = true;
    }

    Quaternion toRotation;
    private void Update()
    {
        if (playerInAimRange)
        {
            targetPoint.position = Vector3.MoveTowards(targetPoint.position, new Vector3(player.position.x, 1.5f, player.position.z), Time.deltaTime * 2500);
            Vector3 direction = (targetPoint.position - attackPoint.position).normalized;
            toRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, 1000f * Time.deltaTime);
        }
        if (playerInAttackRange)
            AttackPlayer();
    }

    private void AttackPlayer()
    {
        //targetPoint.position = Vector3.MoveTowards(targetPoint.position, new Vector3(player.position.x, 1.5f, player.position.z), Time.deltaTime * 2500);
        //transform.LookAt(player.transform);
        //transform.LookAt(targetPoint);

        if (!alreadyAttacked)
        {
            Shoot();
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    private void Shoot()
    {
        foreach (var particle in muzzleFlash)
        {
            particle.Emit(1);
        }

        Vector3 direction = targetPoint.position - attackPoint.position;
        direction = direction.normalized;

        var tracer = Instantiate(tracerEffect, attackPoint.position, Quaternion.identity);
        tracer.AddPosition(attackPoint.position);

        GameObject currentBullet = Instantiate(bulletPrefab, attackPoint.position, Quaternion.identity);
        currentBullet.transform.forward = direction;
        currentBullet.GetComponent<Rigidbody>().AddForce(15 * direction, ForceMode.Impulse);
        tracer.transform.SetParent(currentBullet.transform);

        FindObjectOfType<AudioManager>().Play("Shot");

    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        //Debug.Log(health);

        if(health <= 0)
        {
            if (dropPowerUP != null)
            {
                GameObject powerUP = Instantiate(dropPowerUP, new Vector3(transform.position.x, 1, transform.position.z), Quaternion.identity);
                //dropPowerUP.transform.position.Set(transform.position.x, 1, transform.position.z);
                //dropPowerUP.SetActive(true);

            }
            DestroyEnemy();
        }
    }

    private void DestroyEnemy()
    {
        Destroy(targetPoint.gameObject);
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        //Gizmos.DrawSphere(transform.position, attackRange);
        Gizmos.DrawWireSphere(transform.position, radius);
        Vector3 view1 = DirectionFromAngle(transform.eulerAngles.y, -angle / 2);
        Vector3 view2 = DirectionFromAngle(transform.eulerAngles.y, angle / 2);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + view1 * radius);
        Gizmos.DrawLine(transform.position, transform.position + view2 * radius);

        if (playerInAttackRange)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, player.position);
        }
    }

    private Vector3 DirectionFromAngle(float eulerY, float angleInDegrees)
    {
        angleInDegrees += eulerY;
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}
