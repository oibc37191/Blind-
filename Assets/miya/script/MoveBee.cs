using UnityEngine;
using UnityEngine.AI;

public class MoveBee : MonoBehaviour
{
    [Header("巡回地点")]
    public Transform pointA;
    public Transform pointB;

    [Header("追跡設定")]
    public float searchDistance = 5.0f;

    [Header("フラフラ移動")]
    public Transform model;
    public float waveSpeed = 5.0f;
    public float waveHeight = 0.2f;
    public float sideWaveAmount = 0.1f;

    private Transform player;
    private NavMeshAgent agent;

    private Transform currentTarget;
    private bool chasing = false;

    private Vector3 modelStartPos;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject obj = GameObject.FindGameObjectWithTag("Player");
        if (obj != null)
        {
            player = obj.transform;
        }

        currentTarget = pointB;
        agent.SetDestination(currentTarget.position);

        if (model != null)
        {
            modelStartPos = model.localPosition;
        }
    }

    void Update()
    {
        // フラフラ移動
        if (model != null&&!chasing)
        {
            float x = Mathf.Sin(Time.time * waveSpeed * 1.3f) * sideWaveAmount;
            float y = Mathf.Sin(Time.time * waveSpeed) * waveHeight;

            model.localPosition =
                modelStartPos + new Vector3(x, y, 0);
        }

        if (player == null)
            return;

        float distance =
            Vector3.Distance(transform.position, player.position);

        // Player発見
        if (distance <= searchDistance)
        {
            chasing = true;
            agent.SetDestination(player.position);
        }
        else
        {
            // Playerを見失った
            if (chasing)
            {
                chasing = false;
                agent.SetDestination(currentTarget.position);
            }

            // 巡回
            if (!agent.pathPending &&
                agent.remainingDistance <= agent.stoppingDistance)
            {
                currentTarget =
                    (currentTarget == pointA) ? pointB : pointA;

                agent.SetDestination(currentTarget.position);
            }
        }
    }
}