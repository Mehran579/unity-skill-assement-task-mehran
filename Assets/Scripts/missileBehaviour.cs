using UnityEngine;

public class missileBehaviour : MonoBehaviour
{
    public ParticleSystem explosion;
    public float explosionRadius;
    public float explosionPower;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))                //ignore collision with player
            return;
        
        Instantiate(explosion, transform.position, Quaternion.identity);         //spawing explosion effect
        

        //Applying an explosive force in given explosionRadius 
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);          
        foreach (Collider hit in hits)
        {
            Rigidbody hitrb = hit.attachedRigidbody;
            if (hitrb == null || hitrb == GetComponent<Rigidbody>() || hitrb.CompareTag("Player")) continue;
            hitrb.AddExplosionForce(explosionPower, transform.position, explosionRadius, 3f, ForceMode.Impulse);           
        }

        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyManager>().hit();                   //calls the function on enemy
        }

        if (other.CompareTag("Target"))                            //destroys target on direct impact
            Destroy(other.gameObject, 0.5f);

        Destroy(gameObject);
    }

    //Destroy the bullet if hit nothing;
    
    private void Awake()
    {
        Destroy(gameObject,3f);
    }
}
