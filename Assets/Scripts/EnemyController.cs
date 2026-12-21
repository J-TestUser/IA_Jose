using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public enum States
    {
        Patrolling,

        Chasing, 

        Searching,

        Attacking
    }

    public States _currentState;

    //Patrol Points
    [SerializeField] private Transform[] _patrolPoints;
    [SerializeField] private int _patrolIndex;

    //Patrol area (Square)
    [SerializeField] private Vector2 _patrolAreaSize;
    [SerializeField] private Transform _patrolAreaCenter;

    private NavMeshAgent _agent;

    //Player Detection
    private Transform _playerTransform;
    [SerializeField] private float _detectionRange = 5f;

    //Search
    private float _searchTime;
    [SerializeField] private float _searchWaitTime = 10f;
    [SerializeField] private float _searchRadius = 5f;
    private Vector3 _playerLastKnownPosition;

    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Start()
    {
        _currentState = States.Patrolling;

        //SetRandomPatrolPoint();
        SetRandomAreaPoint();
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
            case States.Searching:
                Search();
                break;
            case States.Attacking:
                Attack();
                break;
        }
    }

    void Patrol()
    {
        if(PlayerOnRange())
        {
            _currentState = States.Chasing;
        }

        if(_agent.remainingDistance < 0.3f)
        {
            //SetRandomPatrolPoint();
            SetRandomAreaPoint();
        }
    }

    void Chase()
    {
        if(!PlayerOnRange())
        {
            _currentState = States.Searching;
            _playerLastKnownPosition = _playerTransform.position;
        }
        _agent.SetDestination(_playerTransform.position);
    }
    
    void Search()
    {
        if(PlayerOnRange())
        {
            _currentState = States.Chasing;
            _searchTime = 0;
        }
        _searchTime += Time.deltaTime;

        if(_searchTime < _searchWaitTime)
        {
            if(_agent.remainingDistance < 0.3f)
            {
                Vector3 randomPosition;
                if(SetRandomSearchPoint(_playerLastKnownPosition, _searchRadius, out randomPosition))
                {
                    _agent.SetDestination(randomPosition);
                } 
            }
        } 
        else
        {
            _currentState = States.Patrolling;
            _searchTime = 0;
        } 
    }

    void Attack()
    {

    }



    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0, _patrolPoints.Length);
        _agent.SetDestination(_patrolPoints[_patrolIndex].position);
    }

    void SetRandomAreaPoint()
    {
        float RandomX = Random.Range(-_patrolAreaSize.x / 2, _patrolAreaSize.x / 2);
        float RandomY = Random.Range(-_patrolAreaSize.y / 2, _patrolAreaSize.y / 2);

        Vector3 RandomPoint = new Vector3 (_patrolAreaCenter.position.x + RandomX, _patrolAreaCenter.position.y + RandomY, _patrolAreaCenter.position.z + RandomY);
        _agent.SetDestination(RandomPoint);
    }

    bool SetRandomSearchPoint(Vector3 center, float radius, out Vector3 point)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * radius;
        
        NavMeshHit hit;
        if(NavMesh.SamplePosition(randomPoint, out hit, 4, NavMesh.AllAreas))
        {
            point = hit.position;
            return true;
        }
        point = Vector3.zero;
        return false;
    }

    bool PlayerOnRange()
    {
        return Vector3.Distance(transform.position, _playerTransform.position) < _detectionRange;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_patrolAreaCenter.position, new Vector3(_patrolAreaSize.x, 2, _patrolAreaSize.y));

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);
    }
}

