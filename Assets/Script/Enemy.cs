using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent agent;
    GameManager GMI;
    [SerializeField] Animator zombieanimator;

    void Start()
    {
        GMI = GameManager.Instance;

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
    }

    void Update()
    {
        if (GMI.IsGameOver)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            zombieanimator.SetBool("GameOver", true);
            return;
        }

        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player != null)
        {
            agent.SetDestination(player.position);

            if (agent.velocity != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(agent.velocity);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Bullet>() != null)
        {
            Die();
        }
    }

    private void Die()
    {
        AudioManager.Instance.PlaySfX("zombieDeath");
        PlayerScore playerScore = FindFirstObjectByType<PlayerScore>();
        if (playerScore != null)
        {
            playerScore.AddKillPoints();
        }
        Destroy(gameObject);
    }
}
