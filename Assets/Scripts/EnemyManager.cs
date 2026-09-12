using UnityEngine;
using UnityEngine.AI;

public class EnemyManager : MonoBehaviour
{
    NavMeshAgent agent;
    Animator anim;

    public float turningSpeed;


    [Header("Bullet stats")]
    public Transform shootPos;
    public GameObject bulletPrefab;
    public float bulletSpeed;

    [Header("Player Detection")]
    Transform player;
    public float detectionRadius;


    public Transform[] wayPoints;
    int currentIndex;

    public bool hasDied;

    enum state { patrol, shoot, death };
    state currentState = state.patrol;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        player = GameObject.FindWithTag("Player").transform;
    }

    private void Update()
    {
        switch (currentState)
        {
            case state.patrol:
                Patrol();
                break;
            case state.shoot:
                Shoot();
                break;
            case state.death:
                Death();
                break;
            default:
                Patrol();
                break;
        }
    }

    void Patrol()
    {
        anim.SetBool("shooting", false);

        agent.isStopped = false;

        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            GoToNextPoint();
        }

        if (PlayerInRadius())
        {
            currentState = state.shoot;
        }
    }
    private void Death()
    {
        if (!hasDied)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            //anim.SetBool("shooting", false);
            anim.SetTrigger("death");
            GetComponent<Collider>().enabled = false;
            hasDied = true;
        }
    }
    public void hit()
    {
        currentState = state.death;             //called through the missile
    }
    public void dead()
    {
        Destroy(transform.root.gameObject);
    }
    private void Shoot()
    {
        anim.SetBool("shooting", true);

        agent.isStopped = true;
        agent.velocity = Vector3.zero;

        Vector3 dir = player.position - transform.position;
        dir.y = 0;
        Quaternion targetRotation = Quaternion.LookRotation(dir, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turningSpeed * Time.deltaTime);

        if (!PlayerInRadius())
        {
            GoToNextPoint();
            currentState = state.patrol;
        }
    }

    public void shooting()
    {
        Rigidbody rb = Instantiate(bulletPrefab, shootPos.position, transform.rotation).GetComponent<Rigidbody>();
        rb.AddForce((player.position - shootPos.position).normalized * bulletSpeed, ForceMode.Impulse);
        Destroy(rb.gameObject, 1f);
    }

    private void GoToNextPoint()
    {
        if (wayPoints.Length == 0)
            return;

        agent.SetDestination(wayPoints[currentIndex].position);

        currentIndex++;

        if (currentIndex >= wayPoints.Length)
            currentIndex = 0;
    }
    private bool PlayerInRadius()
    {
        Vector3 direction = player.position - shootPos.position;

        if (direction.magnitude > detectionRadius)
            return false;

        if (Physics.Raycast(shootPos.position, direction.normalized, out RaycastHit hit, direction.magnitude))
        {
            Debug.DrawLine(shootPos.position, hit.point, Color.green);
            if (hit.transform.CompareTag("Player"))
                return true;
        }

        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}


