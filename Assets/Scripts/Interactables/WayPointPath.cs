using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WayPointPath : MonoBehaviour
{
    public Transform GetWaypoint(int waypointIndex)
    {
        return transform.GetChild(waypointIndex);
    }

    public int GetNextWaypointIndex(int current)
    {
        int nextWayPoint = current + 1;

        if(nextWayPoint == transform.childCount)
        {
            nextWayPoint = 0;
        }

        return nextWayPoint;
    }
}
