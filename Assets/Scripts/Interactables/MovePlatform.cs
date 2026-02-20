using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlatform: MonoBehaviour
{
    //[SerializeField] private float speed;
    private float speed = 2f;
    [SerializeField] private WayPointPath wpPath;
    [SerializeField] private bool isObstacle;

    private int targetIndex;
    private Transform previous;
    private Transform target;

    private float timeToWaypoint;
    private float elapsedTime;

    [SerializeField] private bool move;
    private bool isMoving;
    [SerializeField] private bool moveOnce;
    private bool onDestination = false;

    private Vector3 lastPosition;

    private Vector3 startPos;
    private Quaternion startRot;
    private int startIndex;

    bool isRewarded = false;

    private void Start()
    {
        speed = Random.Range(1f, 3f);
        if (isObstacle)
        {
            move = Random.value > 0.2f;
        }
            
        //speed = 2f;
        lastPosition = transform.position;
        startPos = transform.position;
        startRot = transform.rotation;
        startIndex = targetIndex;

        if (wpPath != null)        
            TargetNextWaypoint();
    }

    public void ResetPlatform()
    {
        // Stop movement
        //move = false;
        //isMoving = false;
        
        //onDestination = false;
        isRewarded = false;
        speed = Random.Range(0.8f, 2f);
        // Reset position & rotation
        //transform.position = startPos;
        //transform.rotation = startRot;

        // Reset waypoint logic
        //targetIndex = startIndex;
        //elapsedTime = 0f;
        //timeToWaypoint = 0f;

        // Re-initialize path
       // if (wpPath != null)
       //     TargetNextWaypoint();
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
        lastPosition = transform.position;

    }

    // Returns +1 if moving forward, -1 if backward
    public float GetMoveDirection()
    {
        
        if (previous == null || target == null)
            return 0f;

        float deltaZ = target.position.z - previous.position.z;

        return Mathf.Sign(deltaZ);
        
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

    public bool getIsRewarded()
    {
        return isRewarded;
    }

    public void setIsRewarded(bool setRewarded)
    {
        isRewarded = setRewarded;
    }

    public void setMove(bool setMove)
    {
        move = setMove;
    }
}
