using UnityEngine;
using System.Collections.Generic;

public class FollowWaypoint : MonoBehaviour
{

    public List<GameObject> waypoints = new List<GameObject>();
    public float DistanceCheck = 0.5f;
    public float speed = 5f;
    private int currentWaypoint = 0;
    private float rotSpeed = 5f;


    void Update()
    {
        if (Vector3.Distance(gameObject.transform.position, waypoints[currentWaypoint].transform.position) <= 0.5)
        {
            if (currentWaypoint == waypoints.Count - 1) currentWaypoint = 0;
            else currentWaypoint++; 
          return;
        }
        gameObject.transform.position = Vector3.MoveTowards(gameObject.transform.position, waypoints[currentWaypoint].transform.position, speed * Time.deltaTime);

        Vector3 direction = (waypoints[currentWaypoint].transform.position - gameObject.transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        gameObject.transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotSpeed);
        Debug.Log("Move toward waypoint:" + currentWaypoint);
    }
}


