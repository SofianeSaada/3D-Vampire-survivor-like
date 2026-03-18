using UnityEngine;

public class Bullet : MonoBehaviour
{
    Vector3 _startPos;
    [SerializeField] private float _maxRange;

    public float MaxRange
    {
        set { _maxRange = value; }
    }
    void Start()
    {
        _startPos = transform.position;
    }

    void Update()
    {
        if (Vector3.Distance(_startPos, transform.position) >= _maxRange)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
