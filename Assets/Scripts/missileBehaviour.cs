using UnityEngine;

public class missileBehaviour : MonoBehaviour
{
    public ParticleSystem explosion;
    public float explosionRadius;
    public float explosionPower;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            return;
        
        Instantiate(explosion, transform.position, Quaternion.identity);
        
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hit in hits)
        {
            Rigidbody hitrb = hit.attachedRigidbody;
            if (hitrb == null || hitrb == GetComponent<Rigidbody>() || hitrb.CompareTag("Player")) continue;
            hitrb.AddExplosionForce(explosionPower, transform.position, explosionRadius, 3f, ForceMode.Impulse);
        }

        if (other.CompareTag("Enemy"))
        {
            Debug.Log("hit");
            other.GetComponent<EnemyManager>().hit();
        }

        if (other.CompareTag("Target"))
            Destroy(other.gameObject, 0.5f);

        Destroy(gameObject);
    }
    private void Awake()
    {
        Destroy(gameObject,7f);
    }
}
