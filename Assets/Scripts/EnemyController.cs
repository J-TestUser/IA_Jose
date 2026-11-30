using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public enum States
    {
        Patrolling,

        Chasing, 

        Attacking
    }

    public States _currentState;

    [SerializeField] private Transform[] _patrolPoints;
    [SerializeField] private int _patrolIndex;

    private NavMeshAgent _agent;

    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        _currentState = States.Patrolling;

        SetRandomPatrolPoint();
    }

    // Update is called once per frame
    void Update()
    {
        switch (_currentState)
        {
            case States.Patrolling:
                Patrol();
                break;
            case States.Chasing:
                Chase();
                break;
            case States.Attacking:
                Attack();
                break;
        }
    }

    void Patrol()
    {
        if(_agent.remainingDistance < 0.3f)
        {
            SetRandomPatrolPoint();
        }
    }

    void Chase()
    {

    }

    void Attack()
    {

    }

    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0, _patrolPoints.Length);
        _agent.SetDestination(_patrolPoints[_patrolIndex].position);
    }
}

