using UnityEngine;
using System.Collections;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class EnemyAI : MonoBehaviour
{
    public enum State
    {
        patrolling,
        lookaround,
        running,
        climbing,
        angry
    }

    [Header("Angry")]
    public float angryDuration = 3f;
    private float angryTimer;

    [Header("References")]
    public Transform player;
    public NavMeshAgent agent;
    public Animator animator;

    [Header("Detection")]
    public float detectionRange = 10f;
    public float loseDetectionRange = 14f;

    [Header("Patrolling")]
    public float patrolSampleRadius = 50f;

    [Header("Look Around")]
    public float lookAroundDuration = 2f;
    public float lookRotationSpeed = 120f;

    [Header("Chase")]
    public float chaseUpdateRate = 0.2f;

    [Header("Climb")]
    public float climbDuration = 1.2f;

    private State currentState;
    private State stateBeforeClimb;

    private float stateTimer;
    private float chaseTimer;
    private bool agentReady;
    private bool isRunning;
    private bool isClimbing;

    // ========================= START =========================

    void Start()
    {
        PlaceOnNavMesh();
        ChangeState(State.patrolling);
    }

    void PlaceOnNavMesh()
    {
        agent.enabled = false;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            transform.position = hit.position;

        agent.enabled = true;
        agentReady = agent.isOnNavMesh;
    }

    // ========================= UPDATE =========================

    void Update()
    {
        if (!agentReady) return;

        HandleOffMeshLink();

        if (currentState == State.climbing) return;

        bool seesPlayer = CanDetectPlayer();
        bool playerInSafeZone = IsPlayerOnSafeSurface();

        // Priority 1: If running and player enters safe zone, get angry
        if (currentState == State.running && playerInSafeZone)
        {
            ChangeState(State.angry);
            return;
        }

        // Priority 2: If not running and sees player and player NOT in safe zone, chase
        if (currentState != State.running && currentState != State.angry && seesPlayer && !playerInSafeZone)
        {
            ChangeState(State.running);
            return;
        }

        // Priority 3: If running and lost sight of player, look around
        if (currentState == State.running && !seesPlayer)
        {
            ChangeState(State.lookaround);
            return;
        }

        switch (currentState)
        {
            case State.patrolling:
                PatrolUpdate();
                break;
            case State.angry:
                AngryUpdate();
                break;

            case State.lookaround:
                LookAroundUpdate();
                break;

            case State.running:
                ChaseUpdate();
                break;
        }
    }

    // ========================= STATES =========================

    void PatrolUpdate()
    {
        if (!agent.hasPath || agent.remainingDistance < 1f)
            SetDestinationSafe(GetRandomNavMeshPoint());
    }

    void LookAroundUpdate()
    {
        transform.Rotate(Vector3.up * lookRotationSpeed * Time.deltaTime);
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
            ChangeState(State.patrolling);
    }

    void AngryUpdate()
    {
        angryTimer -= Time.deltaTime;

        if (angryTimer <= 0f)
        {
            ChangeState(State.patrolling);
        }
    }

    void ChaseUpdate()
    {
        chaseTimer -= Time.deltaTime;

        if (chaseTimer <= 0f)
        {
            SetDestinationSafe(player.position);
            chaseTimer = chaseUpdateRate;
        }
    }

    // ========================= SAFE ZONE CHECK =========================

    bool IsPlayerOnSafeSurface()
    {
        if (player == null)
        {
            Debug.LogWarning("Player reference is null!");
            return false;
        }

        bool isSafe = SafeZone.IsPlayerSafe(player);
        return isSafe;
    }

    // ========================= CLIMB HANDLING =========================

    void HandleOffMeshLink()
    {
        if (!agent.isOnOffMeshLink || isClimbing) return;

        OffMeshLinkData linkData = agent.currentOffMeshLinkData;
        NavMeshLink link = linkData.owner as NavMeshLink;

        if (link != null && link.CompareTag("Climb"))
        {
            stateBeforeClimb = currentState;
            StartCoroutine(ClimbLink(linkData));
        }
    }

    IEnumerator ClimbLink(OffMeshLinkData linkData)
    {
        isClimbing = true;
        ChangeState(State.climbing);

        agent.isStopped = true;
        agent.updatePosition = false;
        agent.updateRotation = false;

        animator.SetBool("IsClimbing", true);

        Vector3 start = transform.position;
        Vector3 end = linkData.endPos;

        float t = 0f;
        while (t < climbDuration)
        {
            transform.position = Vector3.Lerp(start, end, t / climbDuration);
            t += Time.deltaTime;
            yield return null;
        }

        transform.position = end;

        animator.SetBool("IsClimbing", false);

        agent.CompleteOffMeshLink();
        agent.updatePosition = true;
        agent.updateRotation = true;
        agent.isStopped = false;

        isClimbing = false;

        if (stateBeforeClimb == State.running)
            ChangeState(State.running);
        else
            ChangeState(State.patrolling);
    }

    // ========================= STATE MANAGEMENT =========================

    void ChangeState(State newState)
    {
        if (currentState == newState) return;

        currentState = newState;

        switch (newState)
        {
            case State.patrolling:
                agent.isStopped = false;
                animator.SetBool("IsRunning", false);
                animator.SetBool("IsAngry", false);

                SetDestinationSafe(GetRandomNavMeshPoint());
                break;

            case State.lookaround:
                agent.ResetPath();
                agent.isStopped = true;
                animator.SetBool("IsRunning", false);
                animator.SetBool("IsAngry", false);

                stateTimer = lookAroundDuration;
                break;

            case State.angry:
                agent.ResetPath();
                agent.isStopped = true;

                animator.SetBool("IsRunning", false);
                animator.SetBool("IsAngry", true);

                angryTimer = angryDuration;
                break;

            case State.running:
                agent.isStopped = false;
                animator.SetBool("IsRunning", true);
                animator.SetBool("IsAngry", false);

                chaseTimer = 0f;
                break;

            case State.climbing:
                agent.ResetPath();
                animator.SetBool("IsClimbing", true);
                animator.SetBool("IsAngry", false);
                break;
        }
    }

    // ========================= DETECTION =========================

    bool CanDetectPlayer()
    {
        if (player == null) return false;

        float dist = Vector3.Distance(transform.position, player.position);

        return currentState == State.running
            ? dist <= loseDetectionRange
            : dist <= detectionRange;
    }

    // ========================= HELPERS =========================

    void SetDestinationSafe(Vector3 pos)
    {
        if (!agentReady) return;

        if (NavMesh.CalculatePath(transform.position, pos, NavMesh.AllAreas, new NavMeshPath()))
            agent.SetDestination(pos);
    }

    Vector3 GetRandomNavMeshPoint()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 random = transform.position + Random.insideUnitSphere * patrolSampleRadius;
            random.y = 0;

            if (NavMesh.SamplePosition(random, out NavMeshHit hit, patrolSampleRadius, NavMesh.AllAreas))
                return hit.position;
        }

        return transform.position;
    }
}