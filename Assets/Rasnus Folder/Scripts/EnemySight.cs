using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Collider))]
public class EnemySight : MonoBehaviour
{
    [Header("Sight")]
    public float viewRadius = 10f;
    [Range(0, 360)] public float viewAngle = 120f;
    public LayerMask targetMask;
    public LayerMask obstacleMask;
    public string targetTag = "Player";

    [Header("Memory")]
    public float memoryTime = 2f;

    [Header("Movement (Chase + Roam)")]
    public NavMeshAgent agent;
    public float roamRadius = 8f;
    public float roamPointDistanceThreshold = 1f;

    private Transform targetTransform;
    private float lastSeenTime = -Mathf.Infinity;
    private bool currentlySeeing = false;
    private Vector3 roamTarget;
    private bool hasRoamTarget = false;

    public TeleportScript teleScript;

    public bool HasMemory => Time.time - lastSeenTime <= memoryTime;
    public Vector3 LastKnownPosition { get; private set; }

    void Start()
    {
        var go = GameObject.FindGameObjectWithTag(targetTag);
        if (go) targetTransform = go.transform;

        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if(teleScript.currentWorld == 3)
        {
            if (targetTransform == null)
            {
                var go = GameObject.FindGameObjectWithTag(targetTag);
                if (go) targetTransform = go.transform;
            }

            if (targetTransform == null) return;

            currentlySeeing = CanSeeTarget(targetTransform);

            if (currentlySeeing)
            {
                lastSeenTime = Time.time;
                LastKnownPosition = targetTransform.position;
            }

            // If we recently saw the player = chase
            if (HasMemory)
            {
                if (agent != null)
                {
                    agent.isStopped = false;

                    // Continuously chase *current* player position (not just last known)
                    // This makes the chase persistent & urgent.
                    agent.SetDestination(targetTransform.position);
                }
            }
        }
        

        else
        {
            // Only roam when absolutely no memory left
            if (agent != null)
            {
                agent.isStopped = false;

                if (!hasRoamTarget || Vector3.Distance(transform.position, roamTarget) < roamPointDistanceThreshold)
                    PickNewRoamPoint();

                agent.SetDestination(roamTarget);
            }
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
    }

    private Vector3 DirFromAngle(float angleDegrees, bool global)
    {
        if (!global) angleDegrees += transform.eulerAngles.y;
        float rad = angleDegrees * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad));
    }
}
