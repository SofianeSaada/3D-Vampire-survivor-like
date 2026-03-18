using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackCooldown = 1.5f;

    private float lastAttackTime = -999f;
    private PlayerHealth currentPlayerInRange;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerHealth>(out var playerHealth))
        {
            currentPlayerInRange = playerHealth;
            TryAttack();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent<PlayerHealth>(out var playerHealth))
        {
            TryAttack();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerHealth>(out var playerHealth))
        {
            currentPlayerInRange = null;
        }
    }

    private void TryAttack()
    {
        if (GameManager.Instance.IsGameOver)
            return;

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            if (currentPlayerInRange != null)
            {
                currentPlayerInRange.TakeDamage(damage);
                lastAttackTime = Time.time;
            }
        }
    }
}