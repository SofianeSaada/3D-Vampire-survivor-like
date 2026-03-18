using UnityEngine;
using UnityEngine.Events;

public class Grenade : MonoBehaviour
{
    [SerializeField] private float explosionDelay;
    [SerializeField] private float explosionRadius;
    [SerializeField] private float explosionForce;
    [SerializeField] private float explosionDamage;

    [SerializeField] UnityEvent _onExplode;
    [SerializeField] float _cooldown;


    private float timeBeforeExplosion;
    private bool hasExploded = false;



    private void Start()
    {
        timeBeforeExplosion = explosionDelay;
    }

    private void Update()
    {
        if (hasExploded)
            return;

        timeBeforeExplosion -= Time.deltaTime;

        if (timeBeforeExplosion <= 0)
        {
            Explode();
        }
    }

    private void Explode()
    {
        hasExploded = true;
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider col in colliders)
        {
            if (col.gameObject == gameObject)
                continue;
            Rigidbody rb = col.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }

            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null)
            {
                PlayerScore playerScore = FindFirstObjectByType<PlayerScore>();
                if (playerScore != null)
                {
                    playerScore.AddKillPoints();
                }
                Destroy(col.gameObject);
            }
        }

        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        GetComponent<Rigidbody>().angularVelocity = Vector3.zero;

        AudioManager.Instance.PlaySfX("explosion");
        _onExplode.Invoke();

        Destroy(gameObject, _cooldown);
    }
}