using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class AttackManager : MonoBehaviour
{
    public GameObject missile;             //missile object refrence
    public float attackCooldown;
    public Transform attackPos;            //muzzle position
    bool canShoot = true;                   //Attack flag to avoid spamming

    public float recoilForce;               //recoil force

    Rigidbody playerRb;

    void Awake()
    {
        playerRb = GetComponent<Rigidbody>();             //Rigidbody cached 
    }

    //--------------------Attack Input------------------
    public void OnAttack(InputAction.CallbackContext context)          
    {
        if (context.performed && canShoot)
            StartCoroutine(Attack());
    }

    //=========Attack Logic======================
    IEnumerator Attack()
    {
        canShoot = false;
        Rigidbody rb = Instantiate(missile, attackPos.position, Camera.main.transform.rotation).GetComponent<Rigidbody>();
        rb.AddForce(rb.transform.forward * 100f, ForceMode.Impulse);
        playerRb.AddForce(-transform.forward * recoilForce, ForceMode.Impulse);
        yield return new WaitForSeconds(attackCooldown);
        canShoot = true;
    }
}
