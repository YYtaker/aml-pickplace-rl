using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class SimplePickPlaceAgent : Agent
{
    [Header("Scene References")]
    public Transform pickupObject;
    public Transform target;

    [Header("Movement Settings")]
    public float moveSpeed = 1.5f;
    public float graspDistance = 0.35f;
    public float successDistance = 0.55f;

    [Header("Workspace")]
    public Vector3 workspaceCenter = Vector3.zero;
    public Vector3 workspaceSize = new Vector3(3.0f, 1.5f, 3.0f);

    private bool hasObject = false;
    private Vector3 holdOffset = new Vector3(0f, -0.25f, 0f);

    private float previousAgentObjectDistance;
    private float previousObjectTargetDistance;

    public override void Initialize()
    {
        ResetEnvironment();
    }

    public override void OnEpisodeBegin()
    {
        ResetEnvironment();
    }

    private void ResetEnvironment()
    {
        hasObject = false;

        transform.localPosition = new Vector3(0f, 0.5f, -1.2f);

        pickupObject.localPosition = new Vector3(
            Random.Range(-1.0f, 1.0f),
            0.25f,
            Random.Range(-0.3f, 0.8f)
        );

        target.localPosition = new Vector3(
            Random.Range(-1.2f, 1.2f),
            0.05f,
            Random.Range(0.8f, 1.3f)
        );

        previousAgentObjectDistance = Vector3.Distance(transform.localPosition, pickupObject.localPosition);
        previousObjectTargetDistance = Vector3.Distance(pickupObject.localPosition, target.localPosition);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition / 3.0f);
        sensor.AddObservation(pickupObject.localPosition / 3.0f);
        sensor.AddObservation(target.localPosition / 3.0f);

        sensor.AddObservation((pickupObject.localPosition - transform.localPosition) / 3.0f);
        sensor.AddObservation((target.localPosition - pickupObject.localPosition) / 3.0f);

        sensor.AddObservation(hasObject ? 1.0f : 0.0f);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float moveX = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        float moveY = Mathf.Clamp(actions.ContinuousActions[1], -1f, 1f);
        float moveZ = Mathf.Clamp(actions.ContinuousActions[2], -1f, 1f);
        float gripAction = Mathf.Clamp(actions.ContinuousActions[3], -1f, 1f);

        Vector3 movement = new Vector3(moveX, moveY, moveZ) * moveSpeed * Time.deltaTime;
        transform.localPosition += movement;

        ClampAgentToWorkspace();

        if (hasObject)
        {
            pickupObject.localPosition = transform.localPosition + holdOffset;
        }

        float agentObjectDistance = Vector3.Distance(transform.localPosition, pickupObject.localPosition);
        float objectTargetDistance = Vector3.Distance(pickupObject.localPosition, target.localPosition);

        AddReward(-0.001f);

        if (!hasObject)
        {
            float approachProgress = previousAgentObjectDistance - agentObjectDistance;
            AddReward(approachProgress * 0.5f);

            if (agentObjectDistance < graspDistance)
            {
                AddReward(0.02f);

                if (gripAction > 0.5f)
                {
                    hasObject = true;
                    AddReward(1.0f);
                }
            }
            else
            {
                if (gripAction > 0.5f)
                {
                    AddReward(-0.01f);
                }
            }
        }
        else
        {
            float transportProgress = previousObjectTargetDistance - objectTargetDistance;
            AddReward(transportProgress * 0.8f);

            if (objectTargetDistance < successDistance)
            {
                AddReward(0.05f);

                if (gripAction < -0.5f)
                {
                    hasObject = false;
                    AddReward(5.0f);
                    EndEpisode();
                }
            }
        }

        previousAgentObjectDistance = agentObjectDistance;
        previousObjectTargetDistance = objectTargetDistance;
    }

    private void ClampAgentToWorkspace()
    {
        Vector3 min = workspaceCenter - workspaceSize / 2f;
        Vector3 max = workspaceCenter + workspaceSize / 2f;

        Vector3 pos = transform.localPosition;

        pos.x = Mathf.Clamp(pos.x, min.x, max.x);
        pos.y = Mathf.Clamp(pos.y, 0.2f, max.y);
        pos.z = Mathf.Clamp(pos.z, min.z, max.z);

        transform.localPosition = pos;
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActions = actionsOut.ContinuousActions;

        continuousActions[0] = Input.GetAxis("Horizontal");
        continuousActions[2] = Input.GetAxis("Vertical");

        if (Input.GetKey(KeyCode.E))
            continuousActions[1] = 1f;
        else if (Input.GetKey(KeyCode.Q))
            continuousActions[1] = -1f;
        else
            continuousActions[1] = 0f;

        if (Input.GetKey(KeyCode.Space))
            continuousActions[3] = 1f;
        else if (Input.GetKey(KeyCode.R))
            continuousActions[3] = -1f;
        else
            continuousActions[3] = 0f;
    }
}