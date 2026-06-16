using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class NiryoJointPickPlaceAgent : Agent
{
    [Header("Robot")]
    public ArticulationBody[] controlledJoints;
    public Transform endEffector;

    [Header("Task Objects")]
    public Transform pickupObject;
    public Transform target;

    [Header("Spawn Settings")]
    public Vector3 objectSpawnCenter = new Vector3(0.35f, 0.25f, 0.25f);
    public Vector3 objectSpawnRange = new Vector3(0.15f, 0f, 0.15f);
    public Vector3 targetSpawnCenter = new Vector3(-0.35f, 0.05f, 0.35f);
    public Vector3 targetSpawnRange = new Vector3(0.15f, 0f, 0.15f);

    [Header("Control")]
    public float jointSpeed = 40f;
    public float jointTargetLimit = 170f;

    [Header("Pick and Place")]
    public float graspDistance = 0.18f;
    public float successDistance = 0.35f;
    public Vector3 holdOffset = new Vector3(0f, -0.08f, 0f);

    private bool hasObject = false;
    private float[] initialJointTargets;
    private float previousEndObjectDistance;
    private float previousObjectTargetDistance;
    private Rigidbody pickupRb;

    public override void Initialize()
    {
        initialJointTargets = new float[controlledJoints.Length];

        for (int i = 0; i < controlledJoints.Length; i++)
        {
            ArticulationDrive drive = controlledJoints[i].xDrive;
            initialJointTargets[i] = drive.target;
        }

        if (pickupObject != null)
        {
            pickupRb = pickupObject.GetComponent<Rigidbody>();
        }

        ResetTask();
    }

    public override void OnEpisodeBegin()
    {
        ResetTask();
    }

    private void ResetTask()
    {
        hasObject = false;

        if (pickupRb != null)
        {
            pickupRb.isKinematic = true;
            pickupRb.linearVelocity = Vector3.zero;
            pickupRb.angularVelocity = Vector3.zero;
        }

        for (int i = 0; i < controlledJoints.Length; i++)
        {
            SetJointTarget(controlledJoints[i], initialJointTargets[i]);
        }

        pickupObject.position = RandomWorldPosition(objectSpawnCenter, objectSpawnRange);
        pickupObject.rotation = Quaternion.identity;

        target.position = RandomWorldPosition(targetSpawnCenter, targetSpawnRange);

        previousEndObjectDistance = Vector3.Distance(endEffector.position, pickupObject.position);
        previousObjectTargetDistance = Vector3.Distance(pickupObject.position, target.position);
    }

    private Vector3 RandomWorldPosition(Vector3 center, Vector3 range)
    {
        return new Vector3(
            center.x + Random.Range(-range.x, range.x),
            center.y + Random.Range(-range.y, range.y),
            center.z + Random.Range(-range.z, range.z)
        );
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Joint positions and velocities
        for (int i = 0; i < controlledJoints.Length; i++)
        {
            float jointPos = 0f;
            float jointVel = 0f;

            if (controlledJoints[i].jointPosition.dofCount > 0)
            {
                jointPos = controlledJoints[i].jointPosition[0];
            }

            if (controlledJoints[i].jointVelocity.dofCount > 0)
            {
                jointVel = controlledJoints[i].jointVelocity[0];
            }

            sensor.AddObservation(jointPos / Mathf.PI);
            sensor.AddObservation(jointVel / 10f);
        }

        // World positions
        sensor.AddObservation(endEffector.position / 3f);
        sensor.AddObservation(pickupObject.position / 3f);
        sensor.AddObservation(target.position / 3f);

        // Relative vectors
        sensor.AddObservation((pickupObject.position - endEffector.position) / 3f);
        sensor.AddObservation((target.position - pickupObject.position) / 3f);

        // Grasp state
        sensor.AddObservation(hasObject ? 1f : 0f);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        AddReward(-0.001f);

        // Control each robot joint with continuous actions
        for (int i = 0; i < controlledJoints.Length; i++)
        {
            float action = Mathf.Clamp(actions.ContinuousActions[i], -1f, 1f);
            ArticulationDrive drive = controlledJoints[i].xDrive;

            float newTarget = drive.target + action * jointSpeed * Time.deltaTime;
            newTarget = Mathf.Clamp(newTarget, -jointTargetLimit, jointTargetLimit);

            SetJointTarget(controlledJoints[i], newTarget);
        }

        if (hasObject)
        {
            pickupObject.position = endEffector.position + holdOffset;
        }

        float endObjectDistance = Vector3.Distance(endEffector.position, pickupObject.position);
        float objectTargetDistance = Vector3.Distance(pickupObject.position, target.position);

        if (!hasObject)
        {
            float approachProgress = previousEndObjectDistance - endObjectDistance;
            AddReward(approachProgress * 0.8f);

            if (endObjectDistance < graspDistance)
            {
                hasObject = true;
                AddReward(1.0f);
                Debug.Log("GRASP: Object attached.");
            }
        }
        else
        {
            float transportProgress = previousObjectTargetDistance - objectTargetDistance;
            AddReward(transportProgress * 1.0f);

            if (objectTargetDistance < successDistance)
            {
                pickupObject.position = target.position + new Vector3(0f, 0.15f, 0f);
                hasObject = false;

                AddReward(5.0f);
                Debug.Log("SUCCESS: Object placed at target.");

                EndEpisode();
            }
        }

        if (endEffector.position.y < 0.05f)
        {
            AddReward(-1.0f);
            EndEpisode();
        }

        previousEndObjectDistance = endObjectDistance;
        previousObjectTargetDistance = objectTargetDistance;
    }

    private void SetJointTarget(ArticulationBody joint, float target)
    {
        ArticulationDrive drive = joint.xDrive;
        drive.target = target;
        drive.stiffness = 100000f;
        drive.damping = 10000f;
        drive.forceLimit = 10000f;
        joint.xDrive = drive;
    }
}