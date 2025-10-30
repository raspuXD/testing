using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Collider))]
public class EnemyPerception : MonoBehaviour
{
    [Header("Sight")]
    public float viewRadius = 10f;
    [Range(0, 360)] public float viewAngle = 120f;
    public LayerMask targetMask;
    public LayerMask obstacleMask;
    public string targetTag = "Player"; [Header("Hearing")]
    public float hearingReach = 15f;
    public float reachedSoundThreshold = 1.5f;

    [Header("Memory")]
    public float memoryTime = 2f;

    [Header("Movement (Chase + Roam)")]
    public NavMeshAgent agent;
    public float roamRadius = 8f;
    public float roamPointDistanceThreshold = 1f;
    public float roamDelay = 3f;

    private Transform targetTransform;
    private float lastSeenTime = -Mathf.Infinity;
    private Vector3 lastHeardPosition;
    private bool hasSoundTarget = false;
    private Vector3 roamTarget;
    private bool hasRoamTarget = false;
    private float roamTimer = 0f;

    public TeleportScript teleScript;

    public bool HasMemory => Time.time - lastSeenTime <= memoryTime;
    public Vector3 LastKnownPosition { get; private set; }

    void Start()
    {
        var go = GameObject.FindGameObjectWithTag(targetTag);
        if (go) targetTransform = go.transform;
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        PickNewRoamPoint();
    }

    void Update()
    {
        if (targetTransform == null)
        {
            var go = GameObject.FindGameObjectWithTag(targetTag);
            if (go) targetTransform = go.transform;
        }

        bool currentlySeeing = false;
        if (targetTransform != null)
            currentlySeeing = CanSeeTarget(targetTransform);

        if (currentlySeeing)
        {
            lastSeenTime = Time.time;
            LastKnownPosition = targetTransform.position;
            hasSoundTarget = false;
            agent.isStopped = false;
            agent.SetDestination(targetTransform.position);
            return;
        }

        if (HasMemory)
        {
            if (agent != null)
            {
                agent.isStopped = false;
                agent.SetDestination(LastKnownPosition);
                return;
            }
        }

        if (hasSoundTarget)
        {
            if (agent != null)
            {
                agent.isStopped = false;
                agent.SetDestination(lastHeardPosition);
                float dist = Vector3.Distance(transform.position, lastHeardPosition);
                if (dist < reachedSoundThreshold)
                {
                    hasSoundTarget = false;
                    roamTimer = roamDelay;
                }
                return;
            }
        }

        HandleRoaming();
    }

    public void HeardSound(Vector3 soundPosition)
    {
        lastHeardPosition = soundPosition;
        hasSoundTarget = true;
        if (agent != null)
        {
            agent.isStopped = false;
            agent.SetDestination(lastHeardPosition);
        }
    }

    public bool CanSeeTarget(Transform t)
    {
        Vector3 dirToTarget = (t.position - transform.position);
        float dist = dirToTarget.magnitude;
        if (dist > viewRadius) return false;

        Vector3 forwardFlat = transform.forward;
        forwardFlat.y = 0;
        Vector3 dirFlat = dirToTarget;
        dirFlat.y = 0;

        if (dirFlat.sqrMagnitude == 0) return true;

        float angleToTarget = Vector3.Angle(forwardFlat.normalized, dirFlat.normalized);
        if (angleToTarget > viewAngle * 0.5f) return false;

        RaycastHit hit;
        Vector3 origin = transform.position + Vector3.up * 0.9f;
        Vector3 dir = (t.position + Vector3.up * 0.9f) - origin;
        if (Physics.Raycast(origin, dir.normalized, out hit, viewRadius, ~0))
        {
            if (hit.transform == t || hit.transform.IsChildOf(t))
                return true;

            if (((1 << hit.collider.gameObject.layer) & obstacleMask) != 0)
                return false;

            return false;
        }

        return false;
    }

    void HandleRoaming()
    {
        if (agent == null) return;

        roamTimer += Time.deltaTime;

        if (!hasRoamTarget || Vector3.Distance(transform.position, roamTarget) < roamPointDistanceThreshold)
        {
            if (roamTimer >= roamDelay)
            {
                PickNewRoamPoint();
                roamTimer = 0f;
            }
        }

        if (hasRoamTarget)
        {
            agent.isStopped = false;
            agent.SetDestination(roamTarget);
        }
    }

    private void PickNewRoamPoint()
    {
        Vector3 randomDirection = UnityEngine.Random.insideUnitSphere * roamRadius;
        randomDirection.y = 0;
        Vector3 candidate = transform.position + randomDirection;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(candidate, out hit, roamRadius, NavMesh.AllAreas))
        {
            roamTarget = hit.position;
            hasRoamTarget = true;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Vector3 leftDir = DirFromAngle(-viewAngle / 2, false);
        Vector3 rightDir = DirFromAngle(viewAngle / 2, false);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + leftDir * viewRadius);
        Gizmos.DrawLine(transform.position, transform.position + rightDir * viewRadius);

        Gizmos.color = HasMemory ? Color.red : Color.gray;
        Gizmos.DrawCube(LastKnownPosition, Vector3.one * 0.3f);

        Gizmos.color = Color.magenta;
        Gizmos.DrawSphere(lastHeardPosition, 0.2f);
    }

    private Vector3 DirFromAngle(float angleDegrees, bool global)
    {
        if (!global) angleDegrees += transform.eulerAngles.y;
        float rad = angleDegrees * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad));
    }
}