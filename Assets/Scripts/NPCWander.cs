
using UnityEngine;

public class NPCWander : NPCComponent
{
    public Area Area;

    enum EState
    {
        Wandering,
        Waiting
    }

    [SerializeField] float minWaitTime = 3f;
    [SerializeField] float maxAdditionalWaitTimeRandom = 10f;
    [SerializeField] private float maxWanderTime = 5f;

    [Header("Debugging")]
    [SerializeField] EState state = EState.Wandering;
    [SerializeField] private float waitTime = 0f;
    [SerializeField] private float wanderTime = 0f;


    private void Start()
    {
        if(Random.Range(0f, 100.0f) > 50f)
        {
            ChangeState(EState.Wandering);
        }
        else
        {
            ChangeState(EState.Waiting); 
            
           
        }
    }

    private void Update()
    {
        if (state == EState.Waiting)
        {
            waitTime -= Time.deltaTime;

            if (waitTime < 0f)
            {
                ChangeState(EState.Wandering);
            }
        }
        else if (state == EState.Wandering)
        {
            wanderTime -= Time.deltaTime;
            if (HasArrived() || wanderTime < 0f) {
                ChangeState(EState.Waiting);
             }
        }
    }

    void ChangeState(EState newState)
    {
        state = newState;

        if(state == EState.Wandering)
        {

            SetRandomDestination();
            npc.Agent.isStopped = false;
            wanderTime = maxWanderTime;

        }
        else if(state == EState.Waiting)
        {
            waitTime = minWaitTime + Random.Range(0f, maxAdditionalWaitTimeRandom);

            npc.Agent.isStopped = true;
        }
    }

    bool HasArrived()
    {
        return npc.Agent.remainingDistance <= npc.Agent.stoppingDistance;
    }

    void SetRandomDestination()
    {
        npc.Agent.SetDestination(Area.GetRandomPoint());
    }
}

