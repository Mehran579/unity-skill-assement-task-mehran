using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DroneManager : MonoBehaviour
{
    Rigidbody rb;              //drone's rigidbody

    Vector2 wasdInput;        //storing horizontal input
    float qeInput;            //storing vertical input

    [Header("Movement Stats")]
    public float movingForce;
    public float flyingforce;
    public float turningSpeed;
    public float tiltingSpeed;
    public float maxtilt;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();           //refrencing the drone's rigidbody;
    }

    //------------------Player INputs-------------------------
    public void OnWASD(InputAction.CallbackContext context)
    {
        wasdInput = context.ReadValue<Vector2>();
    }
    public void OnQE(InputAction.CallbackContext context)
    {
        qeInput = context.ReadValue<float>();
    }

    //===========Applying Forces to the Drone========================
    private void FixedUpdate()
    {
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0f;                // so looking up and down doesn't change the y level      
        camRight.y = 0f;

        camForward.Normalize();           // normalizing after removing the y component so looking up or down won't affect the horizontal speed
        camRight.Normalize();



        Vector3 horizontalForce = ((camForward * wasdInput.y) + (camRight * wasdInput.x)) * movingForce;                //changing the horizontal forward movement towards the camera direction ; 
        Vector3 verticalForce = Vector3.up * qeInput * flyingforce;
        rb.AddForce(horizontalForce + verticalForce, ForceMode.Force);

        //calling tilt funciton
        ApplyTilt();
    }

    //----------------applying rotational tilt to the drone---------------

    private void ApplyTilt()
    {
        float currentYaw = Mathf.MoveTowardsAngle(transform.eulerAngles.y, Camera.main.transform.eulerAngles.y, turningSpeed * 10f * Time.fixedDeltaTime);          //changing the looking direction towards the camera
        float targetPitch = Mathf.MoveTowardsAngle(transform.eulerAngles.x, wasdInput.y * maxtilt, tiltingSpeed * 10f * Time.fixedDeltaTime);                            // calculating tilting in accordnace x-z input
        float targetRoll = Mathf.MoveTowardsAngle(transform.eulerAngles.z, -wasdInput.x * maxtilt, tiltingSpeed * 10f * Time.fixedDeltaTime);
        
        Quaternion targetRotation = Quaternion.Euler(targetPitch, currentYaw, targetRoll);                   //calculating the final rotation
        rb.MoveRotation(targetRotation);
    }

    public void OnRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);               //reloads the current scenne irrespective of it's build / index number;
    }
}
