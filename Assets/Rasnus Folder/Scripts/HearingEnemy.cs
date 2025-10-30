using UnityEngine;
using UnityEngine.AI;

public class HearingEnemy : MonoBehaviour
{
    private NavMeshAgent agent;
    private Vector3 lastHeardPosition;
    private bool hasSoundTarget = false;

    [Header("Roaming Settings")]
    public float roamRadius = 15f;
    public float roamDelay = 3f;
    private float roamTimer = 0f;

    public TeleportScript teleScript;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        PickNewRoamPoint();
    }

    public void HeardSound(Vector3 soundPosition)
    {
        lastHeardPosition = soundPosition;
        hasSoundTarget = true;
        agent.SetDestination(lastHeardPosition);
    }

    void Update()
    {
        
        if(teleScript.currentWorld == 1)
        {
            
            if (hasSoundTarget)
            {
                float distance = Vector3.Distance(transform.position, lastHeardPosition);

                // If reached sound location, stop targeting
                if (distance < 1.5f)
                {
                    hasSoundTarget = false;
                    roamTimer = roamDelay; // force a roam change immediately
                }
            }
            else
            {
                HandleRoaming();
            }
        }
        else
        {
            HandleRoaming();
        }

    }

    void HandleRoaming()
    {
        roamTimer += Time.deltaTime;

        // If time passed and agent reached its roam point → choose another
        if (roamTimer >= roamDelay && agent.remainingDistance < 1f)
        {
            PickNewRoamPoint();
            roamTimer = 0f;
        }
    }

    void PickNewRoamPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * roamRadius;
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, roamRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}
