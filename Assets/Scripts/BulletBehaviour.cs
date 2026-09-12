using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    // Managing enemy bullets
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GetComponentInChildren<Collider>().enabled = false;
        }
    }
}
