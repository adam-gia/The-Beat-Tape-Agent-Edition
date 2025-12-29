using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlatform: MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private WayPointPath wpPath;

    private int targetIndex;
    private Transform previous;
    private Transform target;

    private float timeToWaypoint;
    private float elapsedTime;

    [SerializeField] private bool move;
    private bool isMoving;
    [SerializeField] private bool moveOnce;
    private bool onDestination = false;

    private void Start()
    {
        if (wpPath != null)        
            TargetNextWaypoint();
    }
    
    void FixedUpdate()
    {
        if (move)
        {
            elapsedTime += Time.deltaTime;

            float elapsedPercentage = elapsedTime / timeToWaypoint;
            elapsedPercentage = Mathf.SmoothStep(0, 1, elapsedPercentage);
            transform.position = Vector3.Lerp(previous.position, target.position, elapsedPercentage);
            transform.rotation = Quaternion.Lerp(previous.rotation, target.rotation, elapsedPercentage);

            if (elapsedPercentage >= 1)
            {
                if (!moveOnce)
                    TargetNextWaypoint();
                else
                {
                    onDestination = true;
                    move = false;
                }
            }
        }
    }

    public void movePlatform()
    {
        if (!move) 
        { 
            move = true;
            if (onDestination)
            {
                TargetNextWaypoint();
                onDestination = false;
            }
        }
        //else if (move)
        //{
        //    move = false;
        //}
    }

    private void TargetNextWaypoint()
    {
        previous = wpPath.GetWaypoint(targetIndex);
        targetIndex = wpPath.GetNextWaypointIndex(targetIndex);
        target = wpPath.GetWaypoint(targetIndex);

        elapsedTime = 0;

        float distanceToWP = Vector3.Distance(previous.position, target.position);
        timeToWaypoint = distanceToWP / speed;
    }

    private void OnTriggerStay(Collider other)
    {
        other.transform.SetParent(transform);
        Physics.SyncTransforms();
    }

    private void OnTriggerExit(Collider other)
    {
        other.transform.SetParent(null);
    }
    
}
