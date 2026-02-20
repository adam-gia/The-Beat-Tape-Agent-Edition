using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class SimpleAgent : Agent
{
    private float moveSpeed;
    [SerializeField] private Rigidbody rb;

    [SerializeField] private Transform targetTransform;

    [SerializeField] private Transform spawnPoint;

    private bool onPlatform;

    private MovePlatform plat;

    [SerializeField] private DoorController door;

    // Rewards
    private float goalReward = 10f;
    private float timePenalty = -0.001f;
    private float stationaryPenalty = 0;
    private float fallPenalty = -4f;
    private float wallPenalty = -0.1f;

    private float distanceReward = 0.5f;

    private float getToPlatformReward = 0;
    private float onPlatformReward = 0;

    private float obstaclePenalty = -3f;

    private float newCheckPointReward = 0;
    private float pastCheckPointPenalty = 0;

    private float prevDistance;

    int currCheckpoint = 0;
    public int totalCheckpoints = 1;

    [SerializeField] BlockSpawner blockSpawner;

    public override void OnEpisodeBegin()
    {
        // Init spawn
        Vector3 offset = new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-3f, 3f));
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = spawnPoint.position + offset;

        blockSpawner.SpawnBlocks();

        door.CloseDoor();

        moveSpeed = Random.Range(3f, 7f);

        onPlatform = false;

        prevDistance = Vector3.Distance(transform.position, targetTransform.position);

        currCheckpoint = 0;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        Vector3 toTarget = targetTransform.position - transform.position;

        toTarget = toTarget.normalized;

        sensor.AddObservation(toTarget.x); // Size 1
        sensor.AddObservation(toTarget.z); // Size 1

        sensor.AddObservation(rb.velocity.x); // Size 1
        sensor.AddObservation(rb.velocity.z); // Size 1    

    }

    public override void OnActionReceived(ActionBuffers actions)
    {       
        // Movement
        float moveX = actions.ContinuousActions[0];
        float moveZ = actions.ContinuousActions[1];

        Vector3 move =
            new Vector3(moveX, 0, moveZ) * moveSpeed;

        rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);  

        //rb.AddForce(move, ForceMode.Acceleration);
        //rb.velocity = Vector3.ClampMagnitude(rb.velocity, moveSpeed);

        // Stationary Penalty
        if (rb.velocity.magnitude < 0.01f)
            AddReward(stationaryPenalty);

        // Time Penalty
        AddReward(timePenalty);

        // Fall Penalty
        if(transform.position.y < -5f)
        {
            AddReward(fallPenalty);
            EndEpisode();
        }

        // Distance from goal
        float currentDistance = Vector3.Distance(transform.position, targetTransform.position);
        float delta = prevDistance - currentDistance;
        
        AddReward(Mathf.Clamp(delta * distanceReward, -0.02f, 0.02f));

        prevDistance = currentDistance;
   
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        // Manual testing
        var cont = actionsOut.ContinuousActions;
        cont[0] = Input.GetAxis("Horizontal");
        cont[1] = Input.GetAxis("Vertical");

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Goal"))
        {
            AddReward(goalReward);
            EndEpisode();
        }     

    }

    private void OnTriggerExit(Collider other)
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall")) 
        {
            AddReward(wallPenalty);
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            AddReward(obstaclePenalty);
            EndEpisode();
        }

    }
}
